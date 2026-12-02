'use strict';
const configTabs={info:'Info',instructions:'Instructions',skills:'Skills',tools:'Tools',state:'State',history:'Work & history'};
const configViews=new Map();
function editor(i){
  if(!configViews.has(i))configViews.set(i,{tab:'info',draft:{},loading:false});
  return configViews.get(i);
}
function storedSection(i,k){
  const cfg=settings(i);
  if(k!=='skills')return cfg[k];
  const files=overrides[team[i][1]]?.files;
  return {skills:cfg.skills,files:Array.isArray(files)?files.filter(f=>typeof f?.name==='string'&&typeof f.text==='string'):[]};
}
function draftSection(i,k){const d=editor(i).draft;return d[k]??=structuredClone(storedSection(i,k))}
function editPanel(i,k){
  const d=draftSection(i,k),role=team[i][1];let body;
  if(k==='instructions')body=`<label for="instruction-doc">Operating instructions</label><p>Describe the workflow, boundaries, and expected deliverables. Plain text and Markdown are preserved.</p><textarea id="instruction-doc" data-value="instructions" required>${esc(d)}</textarea>`;
  if(k==='tools')body=`<p>Choose which operations this agent is allowed to use. These demo settings do not connect live services.</p><fieldset><legend>Allowed operations</legend>${roleProfiles[role][2].map(t=>`<label class="permission"><input type="checkbox" data-permission value="${esc(t)}" ${d.includes(t)?'checked':''}>${esc(t)}</label>`).join('')}</fieldset>`;
  if(k==='skills')body=`<label for="skill-tags">Skill names</label><input id="skill-tags" data-value="skills" maxlength="400" value="${esc(d.skills)}"><label for="skill-import">Skill files</label><p>Add Markdown, plain text, or JSON documents. Files stay in this browser and are never executed. Up to 12 files, 128 KiB each.</p><input id="skill-import" data-import type="file" accept=".md,.txt,.json" multiple ${editor(i).loading?'disabled':''}><div>${d.files.map((f,j)=>`<details><summary>${esc(f.name)}</summary><label for="skill-file-${j}">File contents</label><textarea id="skill-file-${j}" data-file-index="${j}" spellcheck="false">${esc(f.text)}</textarea><button type="button" class="link" data-remove-file="${j}">Remove ${esc(f.name)}</button></details>`).join('')||'<p>No skill files attached.</p>'}</div>`;
  return `<form data-section-form="${k}">${body}<div class="actions"><button type="button" class="btn" data-discard ${editor(i).loading?'disabled':''}>Discard changes</button><button class="btn primary" ${editor(i).loading?'disabled':''}>Save ${k}</button></div></form>`;
}
function readPanel(i,k){
  const [name,role]=team[i],owned=assignments(i);
  if(k==='info')return `<div class="chat-person">${portrait(i)}<div><h3>${name}</h3><small>${jobTitles[role]} · ${departmentOf(i).name}</small></div></div><p>${agents.find(([r])=>r===role)[2]}</p><small>Reports to ${i===0?'Jordan Davis · Principal Engineer':'Mira Chen · Chief of Staff'}</small>`;
  if(k==='state'){const st=['Blocked','Waiting for approval','In progress','Ready','Planned'].find(s=>owned.some(t=>t.status===s))||'Available';return `<h3>Duty status</h3>${dutyControl(i)}<p>Work status · ${badge(st)}</p><small>Derived from assignments, independent of duty status.</small><div class="actions"><button class="btn primary" data-person="${i}" ${offDuty.has(i)?'disabled':''}>Message ${name.split(' ')[0]}</button></div>`}
  const history=state.events.filter(e=>e.detail.startsWith(role+' ·')||owned.some(t=>e.detail.split(/\s+/).includes(t.id)));
  return `<h3>Assigned work</h3>${owned.length?rows(owned):'<p>No work assigned.</p>'}<h3>Recorded activity</h3>${history.map(e=>`<p><strong>${esc(e.text)}</strong><small>${esc(e.time)} · ${esc(e.detail)}</small></p>`).join('')||'<p>No recorded activity.</p>'}`;
}
function agentConfiguration(i){const k=editor(i).tab;return title('TEAM DIRECTORY / AGENT','Agent Configurations',team[i][0],link('directory','Team directory'))+`<section class="panel" data-config-agent="${i}"><div class="config-tabs" role="tablist" aria-label="Agent configuration">${Object.entries(configTabs).map(([id,label])=>`<button id="tab-${id}" role="tab" data-tab="${id}" aria-controls="config-content" aria-selected="${k===id}" tabindex="${k===id?0:-1}">${label}</button>`).join('')}</div><div id="config-content" class="padded config-panel" role="tabpanel" tabindex="0" aria-labelledby="tab-${k}"><h2>${configTabs[k]}</h2>${['instructions','skills','tools'].includes(k)?editPanel(i,k):readPanel(i,k)}</div></section>`}
const configAgent=el=>Number(el.closest('[data-config-agent]').dataset.configAgent);
function showTab(i,k){editor(i).tab=k;render();$('#tab-'+k)?.focus()}
function refreshAgent(i){if(location.hash==='#'+agentRoute(team[i][0]))render()}
document.addEventListener('keydown',e=>{const tab=e.target.closest('[data-tab]');if(!tab)return;const ids=Object.keys(configTabs),j=ids.indexOf(tab.dataset.tab),n={ArrowLeft:(j+ids.length-1)%ids.length,ArrowRight:(j+1)%ids.length,Home:0,End:ids.length-1}[e.key];if(n!==undefined){e.preventDefault();showTab(configAgent(tab),ids[n])}});
document.addEventListener('click',e=>{const b=e.target.closest('[data-tab],[data-discard],[data-remove-file]');if(!b)return;const i=configAgent(b),v=editor(i);if(b.dataset.tab)return showTab(i,b.dataset.tab);if(v.loading)return;if(b.hasAttribute('data-discard'))delete v.draft[v.tab];else draftSection(i,'skills').files.splice(Number(b.dataset.removeFile),1);render()});
document.addEventListener('input',e=>{const t=e.target;if(!t.closest('[data-config-agent]'))return;const i=configAgent(t);if(t.dataset.value==='instructions')editor(i).draft.instructions=t.value;else if(t.dataset.value==='skills')draftSection(i,'skills').skills=t.value;else if(t.hasAttribute('data-file-index'))draftSection(i,'skills').files[Number(t.dataset.fileIndex)].text=t.value;else if(t.hasAttribute('data-permission'))editor(i).draft.tools=Array.from(t.form.querySelectorAll('[data-permission]:checked'),c=>c.value)});
document.addEventListener('change',async e=>{
  const t=e.target;if(!t.matches('[data-import]'))return;const i=configAgent(t),v=editor(i),d=draftSection(i,'skills'),files=Array.from(t.files);if(!files.length||v.loading)return;
  v.loading=true;refreshAgent(i);
  try{if(d.files.length+files.length>12)throw Error('The limit is 12 files per agent.');const names=new Set(d.files.map(f=>f.name.toLowerCase()));for(const f of files){if(!/\.(md|txt|json)$/i.test(f.name)||f.size>131072)throw Error('Use .md, .txt or .json files up to 128 KiB each.');if(names.has(f.name.toLowerCase()))throw Error('Duplicate file name: '+f.name);names.add(f.name.toLowerCase())}const added=await Promise.all(files.map(async f=>({name:f.name,text:await f.text()})));d.files.push(...added);toast('Files added to draft. Save skills to keep them.')}catch(err){toast(err.message||'File import failed')}finally{v.loading=false;refreshAgent(i)}
});
document.addEventListener('submit',e=>{
  const k=e.target.dataset.sectionForm;if(!['instructions','skills','tools'].includes(k))return;e.preventDefault();const i=configAgent(e.target),role=team[i][1],d=draftSection(i,k);
  if(k==='instructions'&&!d.trim()){toast('Enter instructions before saving.');return}
  if(k==='skills'&&(editor(i).loading||d.files.some(f=>new Blob([f.text]).size>131072))){toast('Finish importing and keep each file within 128 KiB.');return}
  const next={...overrides,[role]:{...overrides[role],...(k==='skills'?d:{[k]:d})}};
  try{localStorage.setItem(configKey,JSON.stringify(next))}catch{toast('Cannot save to browser storage. Your draft is still here.');return}
  overrides=next;delete editor(i).draft[k];render();toast(`${configTabs[k]} saved`);
});