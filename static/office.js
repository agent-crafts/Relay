'use strict';
// Coordinates are office-space x, y, and height. Each camera projects the same room.
const team = [
  ['Mira Chen','Chief of Staff','#d3ac65','#efbf99','#3b302c'],
  ['Theo Park','Architect','#71988b','#e0ac82','#3f3731'],
  ['Imani Cole','Coding','#809cc4','#956346','#392f32'],
  ['Leo Silva','QA','#bd836c','#c8926c','#493426'],
  ['Ava Brooks','Reviewer','#a58cb8','#dfb39c','#714634'],
  ['Sam Reed','Research','#85a56d','#cf9773','#37342a']
];
let angle = 0, chatting = 0, threads = {};
const dutyKey='relay.office.offDuty';
let offDuty=new Set();
try{const saved=JSON.parse(localStorage.getItem(dutyKey));if(Array.isArray(saved))offDuty=new Set(saved.filter(id=>Number.isInteger(id)&&id>=0&&id<team.length))}catch{/* Session only. */}
// Fixed world-space rooms; camera rotation never changes department membership.
const departments = [
  {code:'01', name:'Executive office', color:'#99663b', rug:'#d4ae84', bounds:[-220,-141,-72,-17], seats:[[0,-145,-83]]},
  {code:'02', name:'Engineering', color:'#346c65', rug:'#b4cebb', bounds:[-68,-141,220,-17], seats:[[1,10,-82],[2,146,-75]]},
  {code:'03', name:'Research lab', color:'#625889', rug:'#cac3d5', bounds:[-220,28,-72,141], seats:[[5,-145,75]]},
  {code:'04', name:'Quality & review', color:'#456c89', rug:'#b7cbd2', bounds:[-68,28,220,141], seats:[[3,11,70],[4,146,78]]}
];
const departmentOf=i=>departments.find(d=>d.seats.some(([id])=>id===i));
const jobTitles={'Chief of Staff':'Chief of Staff',Architect:'Software Architect',Coding:'Software Engineer',QA:'QA Engineer',Reviewer:'Code Reviewer',Research:'Research Engineer'};
try { threads = JSON.parse(localStorage.getItem('relay.office.chats') || '{}') || {}; } catch { /* Session-only chat. */ }
function portrait(i) {
  const [, , shirt, skin, hair] = team[i];
  return `<svg class="portrait" viewBox="0 0 40 40" aria-hidden="true"><rect width="40" height="40" fill="${shirt}"/><circle cx="22" cy="14" r="20" fill="#fff" opacity=".17"/><path d="M5 42q0-15 15-16 15 1 15 16" fill="${shirt}" stroke="#0002"/><rect x="17" y="22" width="7" height="7" rx="3" fill="${skin}"/><rect x="12" y="8" width="17" height="17" rx="7" fill="${skin}"/><path d="${i%2?'M11 16q-2-13 10-12 11 0 9 13l-5-6-11 2z':'M11 23Q6 4 20 4q14-1 10 15l-5-9-10 5-1 9z'}" fill="${hair}"/><path d="M17 17h1m6 0h1" stroke="#382f2a" stroke-width="1.5"/></svg>`;
}
function officeScene() {
  const a = (38 + angle * 90) * Math.PI / 180, c = Math.cos(a), s = Math.sin(a);
  const depth = (x,y) => x*s+y*c;
  // A steeper camera opens vertical space between desks without stretching avatars or text.
  const point = ([x,y,z]) => [x*c-y*s, depth(x,y)*.66-z*.80];
  const pts = arr => arr.map(v=>point(v).map(n=>n.toFixed(2)).join(',')).join(' ');
  const poly = (p,col) => `<polygon points="${pts(p)}" fill="${col}"/>`;
  const line = (p,q,col,w=1) => `<polyline points="${pts([p,q])}" fill="none" stroke="${col}" stroke-width="${w}"/>`;
  function box(x,y,z,w,d,h,top,left,right) {
    const X=x+w,Y=y+d,Z=z+h,front=s>0?X:x,side=c>0?Y:y;
    return poly([[front,y,z],[front,Y,z],[front,Y,Z],[front,y,Z]],left)+poly([[x,side,z],[X,side,z],[X,side,Z],[x,side,Z]],right)+poly([[x,y,Z],[X,y,Z],[X,Y,Z],[x,Y,Z]],top);
  }
  let room=box(-225,-146,-9,450,292,9,'#dec9a4','#b29570','#a68c70');
  for(let i=-220;i<225;i+=18)room+=line([i,-146,0],[i,146,0],'#cdb794',.8);
  for(let j=-140;j<145;j+=55)for(let i=-220;i<205;i+=36)room+=line([i,j,0],[i+18,j,0],'#cdb794',.7);
  const wx=s>0?-225:220,wy=c>0?-146:141;
  for(const {rug,bounds:[l,t,r,b]} of departments){
    room+=poly([[l,t,0],[r,t,0],[r,b,0],[l,b,0]],rug);
    room+=line([l+5,t+5,0],[r-5,t+5,0],'#fff8e5',1.4);
  }
  room+=box(wx,-146,0,5,292,63,'#b7c8b9','#ced8c6','#c4d2c2')+box(-225,wy,0,450,5,63,'#c3cdbd','#d7dfce','#e2e5d6');
  // A continuous ribbon of glazed windows and framed acoustic panels.
  for(let i=-204;i<213;i+=53){room+=box(i,wy+(c>0?5:-2),19,46,2,32,'#f9f1d9','#a9b7ae','#96bec4');room+=box(i+3,wy+(c>0?7:-3),20,2,1,30,'#ecf4e4','#d3ddd4','#d3ddd4');}
  for(let j=-110;j<125;j+=34)room+=box(wx+(s>0?5:-2),j,22,2,21,26,'#f2ecdb','#a6b8a2','#c7c9aa');
  const furniture=[];const add=(x,y,svg)=>furniture.push({z:depth(x,y),svg});
  // Split into short panes so desks and people occlude the glass in depth order.
  function partition(x,y,dx,dy,height){
    const count=Math.ceil(Math.hypot(dx,dy)/30);
    for(let j=0;j<count;j++){
      const a=x+dx*j/count,b=y+dy*j/count,X=a+dx/count,Y=b+dy/count;
      const pane=poly([[a,b,3],[X,Y,3],[X,Y,height],[a,b,height]],'#aacdca');
      add((a+X)/2,(b+Y)/2,`<g pointer-events="none"><g opacity=".38">${pane}</g>${line([a,b,0],[X,Y,0],'#73877a',2)}${line([a,b,height],[X,Y,height],'#7e978a',1.8)}${line([a,b,0],[a,b,height],'#8aa297',1.4)}</g>`);
    }
  }
  partition(-70,-142,0,124,51);partition(-220,-18,83,0,51);partition(-101,-18,31,0,51);
  partition(-70,28,0,114,31);partition(-220,28,71,0,25);
  // Personal credenza, technical planning board, lab shelves and QA bench.
  add(-149,-128,box(-181,-135,0,65,13,19,'#b9845b','#926747','#815a42'));
  add(63,-128,box(31,-130,0,64,4,48,'#8ba39b','#6f8479','#f3ead5')+line([38,-125,36],[75,-125,36],'#688c78',2)+line([38,-125,29],[64,-125,29],'#99a67c',2));
  add(-194,91,box(-204,64,0,18,51,20,'#b4a2b2','#998296','#9e8da0')+box(-200,73,20,10,15,10,'#e6d8bc','#cebd99','#baae90'));
  add(80,128,box(52,121,0,56,13,15,'#acc1c9','#778e99','#819ba6'));
  for(const d of departments){
    const [l,t,r,b]=d.bounds, x=l+20,y=t<0?b-9:t+9;
    const [u,v]=point([x,y,1]);
    room+=`<g pointer-events="none" transform="translate(${u} ${v})"><rect x="-10" y="-6" width="20" height="12" rx="3" fill="${d.color}"/><text y="3" text-anchor="middle" font-family="monospace" font-size="8" fill="white">${d.code}</text></g>`;
  }
  function plant(x,y){
    const pot=box(x-7,y-7,0,14,14,15,'#d6ad85','#bf936f','#ab805e');
    const [u,b]=point([x,y,14]);let leaves='';
    for(let k=0;k<7;k++)leaves+=`<ellipse cx="0" cy="-8" rx="4" ry="12" transform="rotate(${(k-3)*21})" fill="${['#739477','#47785d','#8ea772'][k%3]}"/>`;
    add(x,y,`${pot}<g transform="translate(${u} ${b})"><g class="studio-leaves" style="--phase:-${(x+225)/90}s">${leaves}</g></g>`);
  }
  plant(-202,-123);plant(199,-120);plant(-202,118);plant(200,117);
  for(const department of departments)for(const [i,x,y] of department.seats){
    const [name,,shirt,skin,hair]=team[i];
    const parts=[];const part=(u,v,svg)=>parts.push({z:depth(u,v),svg});
    let desk='';for(const dx of [-35,32])for(const dy of [-16,13])desk+=box(x+dx,y+dy,0,4,4,24,'#757f70','#677568','#505f56');
    desk+=i===0?box(x-46,y-24,24,92,46,5,'#c09670','#966b4c','#ac815d'):box(x-41,y-20,24,82,42,4,'#f0ddbb','#c6ae87','#d5bc95');
    desk+=box(x-4,y-8,28,8,7,7,'#77817a','#52655b','#56665d')+box(x-17,y-9,33,34,3,20,'#60756b','#41564c','#39554b');
    desk+=box(x-15,y-5.8,35,30,.4,16,'#adcbb7','#9cbfaf','#94b9ac');
    for(let k=0;k<3;k++)desk+=line([x-11,-5.2+y,46-k*4],[x+1+k*2,-5.2+y,46-k*4],'#54867a',1.2);
    if(i===2&&!offDuty.has(i))desk+=`<g class="studio-cursor">${line([x+7,y-5.2,37],[x+7,y-5.2,40],'#406e63',1.4)}</g>`;
    desk+=box(x-11,y+5,28,22,8,1,'#82918a','#68796d','#728077')+box(x+23,y-4,28,9,11,1,'#e5bb78','#b98c4e','#caa773');part(x,y,desk);
    let human=box(x-9,y+23,1,18,16,4,'#758077','#5e6b61','#4f6156')+box(x-3,y+27,4,6,6,10,'#56695b','#435646','#58675d')+box(x-10,y+21,14,20,18,4,'#596e62','#42594f','#496255');
    if(offDuty.has(i)){
      part(x,y+28,human); // Only the chair has been drawn at this point.
      add(x,y,`<g class="empty-desk" aria-label="${name} is off duty">${parts.sort((m,n)=>m.z-n.z).map(p=>p.svg).join('')}</g>`);
      continue;
    }
    const [u,v]=point([x,y+28,18]);human+=`<g transform="translate(${u} ${v})"><g class="studio-idle" style="--phase:-${i*1.63}s"><path d="M-10 1v-10q1-8 10-8t10 8V1q-10 4-20 0" fill="${shirt}"/><circle cy="-21" r="8" fill="${skin}"/><path d="M-8-20q-3-12 8-12 10 0 8 12l-4-5-10 3z" fill="${hair}"/></g></g>`;part(x,y+28,human);
    const [lx,ly]=point([x,y+30,78]),first=name.split(' ')[0];
    const own=tasks().filter(t=>t.agent===team[i][1]);
    const status=['Blocked','Waiting for approval','In progress','Ready','Planned'].find(st=>own.some(t=>t.status===st));
    const [label,color]=({'Blocked':['Blocked','#a14236'],'Waiting for approval':['Approval','#895710'],'In progress':['Working','#216650'],'Ready':['Ready','#47688c'],'Planned':['Planned','#526457']})[status]||['Available','#64726c'];
    const signal=status==='In progress'?`<g fill="#baf7bb">${[0,1,2].map(j=>`<rect class="activity-bar" x="${-24+j*3}" y="5" width="2" height="7" style="--beat:-${(j+i)*.23}s"/>`).join('')}</g>`:`<circle cx="-20" cy="8" r="2.4" fill="#fff"/>`;
    const job=jobTitles[team[i][1]];
    const tip=`<g id="desk-role-${i}" class="desk-tip" role="tooltip"><rect x="-47" y="-34" width="94" height="17" rx="4" fill="#233b30"/><path d="M-4-18l4 5 4-5" fill="#233b30"/><text y="-22" text-anchor="middle" font-size="9" fill="white">${job}</text></g>`;
    add(x,y,`<g role="button" tabindex="0" aria-label="Chat with ${name}, ${label}" aria-describedby="desk-role-${i}" data-person="${i}" class="seat">${parts.sort((m,n)=>m.z-n.z).map(p=>p.svg).join('')}<g transform="translate(${lx},${ly-4})"><rect class="plate" x="-31" y="-12" width="62" height="27" rx="6" fill="#fffdf5" stroke="#a5b39f"/><text class="seatname" text-anchor="middle" font-weight="600" font-size="10" fill="#304837">${first}</text><rect x="-30" y="2" width="60" height="13" rx="5" fill="${color}"/>${signal}<text x="4" y="11.5" text-anchor="middle" font-size="8.8" fill="white">${label}</text>${tip}</g></g>`);
  }
  return `<svg class="scene" viewBox="-292 -242 584 445" aria-label="Isometric engineering office, camera ${angle+1} of 4">${room}${furniture.sort((m,n)=>m.z-n.z).map(p=>p.svg).join('')}</svg>`;
}
const roomCode=d=>`<b class="room-code" style="--dept:${d.color}">${d.code}</b>`;
const agentRoute=name=>'directory/'+name.toLowerCase().replaceAll(' ','-');
function dutyControl(i){return `<label class="duty-control"><input type="checkbox" data-duty="${i}" aria-label="${team[i][0]} on duty" ${offDuty.has(i)?'':'checked'}>${offDuty.has(i)?'Off duty':'On duty'}</label>`}
function teamDirectory(){
  const groups=departments.map(d=>`<section class="directory"><h2 class="department-head">${roomCode(d)} ${d.name}</h2>${d.seats.map(([i])=>`<div class="duty-row"><a class="staff-card" href="#${agentRoute(team[i][0])}">${portrait(i)}<span><b>${team[i][0]}</b><small>${jobTitles[team[i][1]]}</small></span><span class="chev">›</span></a>${dutyControl(i)}</div>`).join('')}</section>`).join('');
  return title('RELAY COMPANY / PEOPLE','Team directory','Select a teammate to view their agent configuration.',link('office','Office'))+`<div class="people-grid">${groups}</div>`;
}
const roleProfiles={
  'Chief of Staff':['Prioritize the daily plan against capacity. Ask Jordan to resolve priority conflicts. Return a plan with owners and dependencies.','Work planning, Coordination, Dependency tracking',['Work queue · draft plans','Activity log · read']],
  Architect:['Compare alternatives and document trade-offs. Request approval before implementation. Deliver a decision record with rationale.','System design, Trade-off analysis, Decision records',['Repository · read','Decision records · draft']],
  Coding:['Implement only approved work in an isolated branch. Ask for clarification when acceptance criteria are ambiguous. Return a diff and test evidence.','Implementation, Refactoring, Unit testing',['Repository · read','Isolated branch · write','Test runner · execute']],
  QA:['Map acceptance criteria to test cases. Record failed checks without marking work complete. Return a validation report.','Test planning, Regression testing, Evidence review',['Test runner · execute','Build results · read']],
  Reviewer:['Review the proposed diff against its acceptance criteria. Flag blocking defects and separate them from suggestions. Do not merge changes.','Code review, Risk assessment, Regression analysis',['Pull requests · read','Review comments · draft']],
  Research:['Compare alternatives using identifiable sources. Separate evidence from assumptions and surface unresolved questions. Deliver a sourced brief.','Technical research, Source evaluation, Synthesis',['Documentation · read','Research briefs · draft']]
};
const configKey='relay.agent-config.v1';let overrides={};
try{const data=JSON.parse(localStorage.getItem(configKey));if(data&&typeof data==='object'&&!Array.isArray(data))overrides=data}catch{}
function settings(i){const role=team[i][1],[instructions,skills,tools]=roleProfiles[role],saved=overrides[role]||{};return {instructions:typeof saved.instructions==='string'?saved.instructions:instructions,skills:typeof saved.skills==='string'?saved.skills:skills,tools:Array.isArray(saved.tools)?tools.filter(t=>saved.tools.includes(t)):tools}}
function companyOffice(){
  const key=departments.map(d=>`<span>${roomCode(d)} ${d.name}</span>`).join('');
  return title('RELAY COMPANY / HEADQUARTERS','The company floor','Visit the executive office or drop by a department to talk with your team.',newBtn)+`<section class="studio"><div class="studio-bar"><div><div class="office-cap">HEADQUARTERS · 01</div><strong>Company floor plan</strong></div>${link('directory','Team directory')}</div><div class="stage"><div id="room">${officeScene()}</div><div class="camera"><button data-turn="-1" aria-label="Rotate office left">↶</button><button data-turn="1" aria-label="Rotate office right">↷</button></div></div><div class="room-key">${key}</div><div class="studio-foot"><span>Select a teammate’s desk to start a chat.</span><span class="office-cap" id="camera-label">CAMERA 0${angle+1} / 04</span></div></section><section class="office-strip"><span class="tile">${icon('pulse')}</span><div><div class="office-cap">FROM THE COMPANY FEED</div><strong>${esc(state.events[0]?.text||'Office opened')}</strong><p>${esc(state.events[0]?.detail||'Engineering HQ')}</p></div>${link('overview','Mission control')}</section>`;
}
const assignments=i=>tasks().filter(t=>t.agent===team[i][1]);
function reply(i,text){const own=assignments(i),open=own.filter(t=>t.status!=='Completed');if(/block|approval|decision/i.test(text)){const list=(i===0?tasks():own).filter(t=>['Waiting for approval','Blocked'].includes(t.status));return list.length?list.map(t=>`${t.id}: ${t.title} — ${t.status.toLowerCase()}.`).join('\n'):'There are no recorded blockers or pending approvals in my scope.'}if(/work|task|status|update|doing|focus|plan/i.test(text))return open.length?'Here’s my current work:\n'+open.map(t=>`${t.id} · ${t.title} (${t.status})`).join('\n'):i===0?`I’m coordinating the plan: ${tasks().length} work items and ${pending().length} pending approvals.`:'I have no open assignments in this workspace.';if(/role|help|responsib/i.test(text))return `My role is ${team[i][1]}. ${agents[i][2]} Ask about my work or blockers.`;return 'I can look up my recorded assignments, blockers, or role in this demo. Which would you like to discuss?'}
function messages(){const history=threads[chatting]||[];$('#thread').innerHTML=[{user:false,text:`Hi, I’m ${team[chatting][0].split(' ')[0]}. What would you like to know about my work?`},...history].map(m=>`<div class="bubble ${m.user?'mine':''}"><small>${m.user?'You':team[chatting][0]}</small>${esc(m.text)}</div>`).join('');$('#thread').scrollTop=$('#thread').scrollHeight;}
function chat(i){chatting=i;const [name,role]=team[i];modal('DIRECT MESSAGE / LOCAL DEMO',`<div class="chat-person">${portrait(i)}<div><h2 id="modalTitle">${name}</h2><small>${role} · Engineering studio</small></div></div>${assignments(i).map(t=>`<button class="link chat-task" data-task="${esc(t.id)}">${esc(t.id)} ↗</button>`).join('')}<div id="thread" class="thread" role="log" aria-label="Conversation"></div><div class="chat-actions"><button data-prompt="What are you working on?">Current work</button><button data-prompt="Any blockers?">Blockers</button><button data-prompt="What is your role?">Role</button></div><form id="composer" class="composer"><input id="message" aria-label="Message ${name}" maxlength="1000" placeholder="Message ${name.split(' ')[0]}…" required><button class="btn primary">Send</button></form><small>Simulated teammate · chats stay in this browser.</small>`);messages();$('#message').focus()}
function sendChat(text){if(!text.trim())return;(threads[chatting]??=[]).push({user:true,text:text.trim()},{user:false,text:reply(chatting,text)});try{localStorage.setItem('relay.office.chats',JSON.stringify(threads))}catch{toast('Chat saved for this session only')}messages();$('#message').value='';$('#message').focus()}
document.addEventListener('click',e=>{const person=e.target.closest('[data-person]'),turn=e.target.closest('[data-turn]'),prompt=e.target.closest('[data-prompt]');if(person)chat(Number(person.dataset.person));else if(turn){angle=(angle+Number(turn.dataset.turn)+4)%4;$('#room').innerHTML=officeScene();$('#camera-label').textContent=`CAMERA 0${angle+1} / 04`}else if(prompt)sendChat(prompt.dataset.prompt)});
document.addEventListener('keydown',e=>{if(e.target.matches('.seat')&&['Enter',' '].includes(e.key)){e.preventDefault();chat(Number(e.target.dataset.person))}});
document.addEventListener('submit',e=>{if(e.target.id==='composer'){e.preventDefault();sendChat($('#message').value)}});
document.addEventListener('change',e=>{
  if(!e.target.matches('[data-duty]'))return;
  const i=Number(e.target.dataset.duty);
  if(e.target.checked)offDuty.delete(i);else offDuty.add(i);
  try{localStorage.setItem(dutyKey,JSON.stringify([...offDuty]))}catch{toast('Duty status changed for this session only')}
  render();document.querySelector(`[data-duty="${i}"]`)?.focus();
});