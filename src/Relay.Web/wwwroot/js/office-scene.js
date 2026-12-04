// Directory-backed architectural scene. No operational events are simulated.
const host = document.getElementById('office-scene');
const message = document.getElementById('office-scene-message');
const roster = [...document.querySelectorAll('[data-office-person]')];
async function initialize() {
    const T = await import('https://cdn.jsdelivr.net/npm/three@0.170.0/build/three.module.js');
    const scene = new T.Scene();
    scene.background = new T.Color(0xe6e8eb);
    const camera = new T.OrthographicCamera(-15,15,10,-10,.1,10000);
    const renderer = new T.WebGLRenderer({ antialias:true });
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
    renderer.shadowMap.enabled = true;
    renderer.toneMapping = T.ACESFilmicToneMapping;
    renderer.toneMappingExposure = 1.05;
    renderer.shadowMap.type = T.PCFSoftShadowMap;
    host.append(renderer.domElement);
    scene.add(new T.HemisphereLight(0xeaf3ff,0x9d9386,1.35));
    const fill=new T.DirectionalLight(0xe5efff,1.1);fill.position.set(12,8,-9);scene.add(fill);
    const sun = new T.DirectionalLight(0xfff2dc,3);
    sun.position.set(-8,18,10); sun.castShadow=true;
    sun.shadow.mapSize.set(2048,2048);
    Object.assign(sun.shadow.camera,{left:-17,right:17,top:17,bottom:-17,near:.5,far:50});
    sun.shadow.bias=-.0005; scene.add(sun);
    const material = (color, extra={}) => new T.MeshStandardMaterial({color,roughness:.75,...extra});
    const wood=material(0x98704e,{roughness:.48}), wall=material(0xf3f2ef), frame=material(0x30383d,{metalness:.35,roughness:.4}), metal=material(0x41484d,{metalness:.25,roughness:.45}), screen=material(0x172f37,{emissive:0x173c48,emissiveIntensity:.5});
    const glass=new T.MeshPhysicalMaterial({color:0xc5e0e8,transparent:true,opacity:.16,roughness:.12,metalness:.1,depthWrite:false,side:T.DoubleSide});
    function mesh(geometry,mat,x,y,z,parent=scene) {
        const m=new T.Mesh(geometry,mat);m.position.set(x,y,z);m.castShadow=!mat.transparent;m.receiveShadow=!mat.transparent;parent.add(m);return m;
    }
    const box=(w,h,d,mat,x,y,z,parent)=>mesh(new T.BoxGeometry(w,h,d),mat,x,y,z,parent);
    const sphere=(r,mat,x,y,z,parent)=>mesh(new T.SphereGeometry(r,20,12),mat,x,y,z,parent);
    const cylinder=(r,h,mat,x,y,z,parent)=>mesh(new T.CylinderGeometry(r,r,h,16),mat,x,y,z,parent);
    const groups=[...document.querySelectorAll('[data-office-room]')].map(room=>({name:room.dataset.roomName,indices:[...room.querySelectorAll('[data-office-person]')].map(b=>roster.indexOf(b))}));
    const columns=Math.max(1,Math.ceil(Math.sqrt(groups.length)));
    const cellWidth=Math.max(8,...groups.map(g=>Math.min(4,Math.max(1,g.indices.length))*3+2));
    const cellDepth=Math.max(6,...groups.map(g=>Math.ceil(g.indices.length/4)*3.5+2));
    const width=columns*(cellWidth+1.6)+1.6,depth=Math.max(1,Math.ceil(groups.length/columns))*(cellDepth+1.6)+1.6;
    const rooms=groups.map((g,i)=>({...g,x:(i%columns-(columns-1)/2)*(cellWidth+1.6),z:(Math.floor(i/columns)-(Math.max(1,Math.ceil(groups.length/columns))-1)/2)*(cellDepth+1.6),w:cellWidth,d:cellDepth}));
    const extent=Math.max(width,depth);
    sun.position.set(-extent*.5,extent,extent*.5);
    Object.assign(sun.shadow.camera,{left:-extent,right:extent,top:extent,bottom:-extent,far:extent*4});
    sun.shadow.camera.updateProjectionMatrix();
    box(width,.35,depth,frame,0,-.2,0);
    const floorCanvas=document.createElement('canvas');floorCanvas.width=512;floorCanvas.height=512;
    const fc=floorCanvas.getContext('2d');const tones=['#c6a57e','#d4b58e','#cfae86','#dfc29b'];
    for(let row=0;row<16;row++){for(let col=-1;col<4;col++){const x=col*160+(row%2)*80;fc.fillStyle=tones[((row*3+col)%4+4)%4];fc.fillRect(x,row*32,159,31);fc.strokeStyle='#9e795b35';for(let k=0;k<3;k++){fc.beginPath();fc.moveTo(x+8,row*32+7+k*7);fc.lineTo(x+150,row*32+9+k*7);fc.stroke();}}}
    const floorTexture=new T.CanvasTexture(floorCanvas);floorTexture.colorSpace=T.SRGBColorSpace;floorTexture.wrapS=floorTexture.wrapT=T.RepeatWrapping;floorTexture.repeat.set(4,3);
    box(width-.3,.12,depth-.3,material(0xffffff,{map:floorTexture}),0,0,0);
    for(const {x,z,w,d,name} of rooms){
        const sign=document.createElement('canvas');sign.width=1024;sign.height=128;const sc=sign.getContext('2d');sc.fillStyle='#30383d';sc.font='bold 72px sans-serif';sc.textAlign='center';sc.textBaseline='middle';sc.fillText(name,512,64,980);
        const signTexture=new T.CanvasTexture(sign);signTexture.colorSpace=T.SRGBColorSpace;
        // Floor lettering follows the right rug edge, starting near the open entrance.
        const signWidth=Math.min(d*.62,5);
        const signHeight=Math.min(.48,w*.075);
        const label=new T.Mesh(new T.PlaneGeometry(signWidth,signHeight),new T.MeshBasicMaterial({map:signTexture,transparent:true,depthWrite:false}));
        label.rotation.set(-Math.PI/2,0,Math.PI/2);
        label.position.set(x+w*.46,.066,z+d*.38-signWidth/2);
        scene.add(label);
        box(w*.84,.025,d*.76,material(0xb7b9b6),x,.075,z);
        box(w,.65,.13,wall,x,.38,z-d/2);
        box(w,1.85,.055,glass,x,1.63,z-d/2);
        for(let j=0;j<=4;j++)box(.065,1.95,.09,frame,x-w/2+j*w/4,1.63,z-d/2);
        box(w,.08,.1,frame,x,2.59,z-d/2);
        box(w,.12,.19,wood,x,.18,z-d/2);
        box(.12,.72,d,wall,x-w/2,.42,z);
        box(w,.065,.12,frame,x,.73,z-d/2);
        // Glass frontage with an open doorway.
        box(w*.58,1.6,.06,glass,x-w*.21,.9,z+d/2);
        for(const dx of [-w/2,w*.08]) box(.07,1.7,.09,frame,x+dx,.9,z+d/2);
        box(w*.58,.07,.09,frame,x-w*.21,1.75,z+d/2);
    }
    function plant(x,z){
        cylinder(.24,.4,material(0xc6aa8e),x,.27,z);
        for(let i=0;i<5;i++){const a=i*2.4;const leaf=sphere(.25,material(0x477b50),x+Math.cos(a)*.19,.65+i*.035,z+Math.sin(a)*.19);leaf.scale.set(.7,1.5,.7);}
    }
    for(const {x,z,w,d} of rooms)plant(x-w/2+.6,z-d/2+.6);
    const avatarProfiles=[["426b59","f2c5a4","302b29","short",true,false],["536b8a","b97852","50372e","short",false,false],["85586c","80503b","191e24","short",false,true],["7c7047","e1aa83","a85c38","short",true,false],["344b54","f4d6b8","6d5544","short",false,false],["80634c","a86d49","d0a15c","short",false,false],["7c7047","80503b","50372e","long",true,false],["344b54","e1aa83","191e24","long",false,true],["80634c","f4d6b8","a85c38","long",false,false],["426b59","a86d49","6d5544","long",true,false],["536b8a","f2c5a4","d0a15c","long",false,false],["85586c","b97852","302b29","long",false,false],["426b59","f4d6b8","191e24","curly",true,true],["536b8a","a86d49","a85c38","curly",false,false],["85586c","f2c5a4","6d5544","curly",false,false],["7c7047","b97852","d0a15c","curly",true,false],["344b54","80503b","302b29","curly",false,false],["80634c","e1aa83","50372e","curly",false,true],["7c7047","f2c5a4","a85c38","bun",true,false],["344b54","b97852","6d5544","bun",false,false],["80634c","80503b","d0a15c","bun",false,false],["426b59","e1aa83","302b29","bun",true,false],["536b8a","f4d6b8","50372e","bun",false,true],["85586c","a86d49","191e24","bun",false,false]];
    const people=[];
    const moving=[];
    function workstation(x,z,index){
        const g=new T.Group();g.position.set(x,0,z);scene.add(g);
        box(2.05,.075,1.08,wood,0,1.02,0,g);
        box(.42,.76,.85,wall,-.73,.48,0,g);
        for(let i=0;i<3;i++)box(.29,.025,.04,metal,-.73,.27+i*.23,.44,g);
        for(const a of [-.86,.86])for(const b of [-.34,.34])box(.08,.95,.08,metal,a,.53,b,g);
        box(.8,.48,.045,metal,0,1.43,-.27,g);box(.73,.41,.025,screen,0,1.43,-.213,g);
        for(let i=0;i<5;i++)box(.22+(i%3)*.1,.012,.006,material(i%2?0x7ca7b5:0xb3c7a4),-.13,1.57-i*.055,-.196,g);
        box(.07,.18,.07,metal,0,1.16,-.27,g);box(.32,.04,.23,metal,0,1.1,-.27,g);
        box(.58,.035,.2,wall,0,1.105,.22,g);for(let i=0;i<9;i++)box(.045,.012,.12,metal,-.24+i*.06,1.129,.22,g);box(.12,.04,.2,metal,.45,1.12,.22,g);box(.25,.035,.32,material(0xe6e5d6),-.72,1.11,.1,g);cylinder(.09,.15,wall,.78,1.16,.12,g);
        box(.7,.13,.7,metal,0,.64,1.05,g);box(.7,.66,.13,metal,0,.99,1.38,g);cylinder(.08,.52,metal,0,.33,1.05,g);
        for(let i=0;i<5;i++){const a=i*Math.PI*2/5;const leg=box(.075,.06,.43,metal,Math.sin(a)*.2,.14,1.05+Math.cos(a)*.2,g);leg.rotation.y=a;sphere(.06,metal,Math.sin(a)*.4,.09,1.05+Math.cos(a)*.4,g);}
        const status=roster[index].dataset.status;
        if(status==='Offline')return;
        const person=new T.Group();person.position.set(0,0,.95);g.add(person);
        const avatarId=Number(roster[index].querySelector('img')?.src.match(/avatar-(\d+)\.svg/)?.[1]);
        const [shirtColor,skinColor,hairColor,style,glasses,beard]=avatarProfiles[avatarId-1]||avatarProfiles[0];
        const skin=material('#'+skinColor),shirt=material('#'+shirtColor),hair=material('#'+hairColor),pants=material(0x34434a);
        const upper=new T.Group();upper.position.y=.76;person.add(upper);
        const torso=mesh(new T.CapsuleGeometry(.23,.38,5,12),shirt,0,.27,0,upper);torso.scale.set(1,1,.7);
        cylinder(.09,.15,skin,0,.63,0,upper);
        const headJoint=new T.Group();headJoint.position.y=.69;upper.add(headJoint);
        const headPivot=new T.Group();headPivot.position.y=-1.45;headJoint.add(headPivot);
        const head=sphere(.24,skin,0,1.58,0,headPivot);head.scale.set(.88,1.12,.92);
        const cap=sphere(.245,hair,0,1.69,.035,headPivot);cap.scale.set(.94,.65,.95);
        const eyes=material(0x332a26);
        for(const side of [-1,1]){sphere(.025,eyes,side*.078,1.60,-.211,headPivot);sphere(.052,skin,side*.21,1.57,0,headPivot);}
        sphere(.04,skin,0,1.55,-.23,headPivot);
        if(style==='long'){for(const side of [-1,1]){const lock=sphere(.115,hair,side*.19,1.48,.045,headPivot);lock.scale.set(.85,2.1,1.1);}const back=sphere(.21,hair,0,1.48,.12,headPivot);back.scale.set(1,1.55,.65);}
        if(style==='curly')for(let i=0;i<7;i++){const a=i*Math.PI*2/7;sphere(.105,hair,Math.sin(a)*.15,1.78,Math.cos(a)*.13,headPivot);}
        if(style==='bun')sphere(.12,hair,.14,1.83,.12,headPivot);
        if(beard){const chin=sphere(.15,hair,0,1.46,-.135,headPivot);chin.scale.set(1,.65,.65);}
        if(glasses){for(const side of [-1,1]){const rim=mesh(new T.TorusGeometry(.068,.009,8,20),metal,side*.078,1.60,-.225,headPivot);rim.scale.y=.85;}box(.035,.012,.015,metal,0,1.60,-.23,headPivot);}
        const arms=[];
        for(const side of [-1,1]){
            const shoulder=new T.Vector3(side*.25,.47,-.02);
            const upperArm=mesh(new T.CapsuleGeometry(.075,.1,4,8),shirt,0,0,0,upper);
            const forearm=mesh(new T.CapsuleGeometry(.06,.12,4,8),skin,0,0,0,upper);
            const hand=sphere(.07,skin,0,0,0,upper);hand.scale.set(1,.65,1.3);
            arms.push({side,shoulder,upperArm,forearm,hand});
            const thigh=mesh(new T.CapsuleGeometry(.105,.3,4,8),pants,side*.13,.66,-.2,person);thigh.rotation.x=Math.PI/2;
            box(.17,.43,.18,pants,side*.13,.42,-.39,person);box(.19,.13,.32,metal,side*.13,.17,-.47,person);
        }
        moving.push({upper,headJoint,index,arms,status});
        person.traverse(o=>{if(o.isMesh){o.userData.person=index;people.push(o);}});
        const canvas=document.createElement('canvas');canvas.width=256;canvas.height=64;
        const ctx=canvas.getContext('2d');ctx.fillStyle=({Working:'#256e4b',Idle:'#2563a0',Waiting:'#94600c',Blocked:'#b45309',Error:'#b91c1c',Offline:'#64748b'})[status]||'#183b2a';ctx.fillRect(0,0,256,64);ctx.fillStyle='white';ctx.font='bold 24px sans-serif';ctx.textAlign='center';ctx.fillText(roster[index].dataset.name,128,27);ctx.font='18px sans-serif';ctx.fillText(roster[index].dataset.status,128,51);
        const label=new T.Sprite(new T.SpriteMaterial({map:new T.CanvasTexture(canvas),depthTest:false}));label.position.set(x,2.3,z+.95);label.scale.set(2.5,.625,1);scene.add(label);
    }
    for(const {x,z,w,d,indices} of rooms)indices.forEach((index,i)=>workstation(x-w/2+2+(i%4)*3,z-d/2+1.4+Math.floor(i/4)*3.5,index));
    const defaultDistance=Math.max(10,extent*1.05);
    const defaultElevation=Math.atan(.78);
    let angle=.72,elevation=defaultElevation,distance=defaultDistance;
    const target=new T.Vector3();
    const clamp=(v,min,max)=>Math.max(min,Math.min(max,v));
    function render(){
        const w=host.clientWidth,h=host.clientHeight;if(!w||!h)return;
        renderer.setSize(w,h,false);
        const aspect=w/h,half=distance*.43*Math.max(1,1.35/aspect);
        camera.left=-half*aspect;camera.right=half*aspect;camera.top=half;camera.bottom=-half;camera.updateProjectionMatrix();
        // Keep the center ray on the floor, inset from its perimeter.
        // Project along the viewing direction to preserve screen-space panning.
        const groundOffset=target.y/Math.tan(elevation);
        target.set(
            clamp(target.x-groundOffset*Math.sin(angle),-width*.4,width*.4),
            0,
            clamp(target.z-groundOffset*Math.cos(angle),-depth*.4,depth*.4)
        );
        const r=extent*1.8/Math.cos(defaultElevation);
        camera.position.set(Math.sin(angle)*Math.cos(elevation)*r,Math.sin(elevation)*r,Math.cos(angle)*Math.cos(elevation)*r).add(target);
        camera.lookAt(target);camera.updateMatrixWorld();renderer.render(scene,camera);
    }
    function orbit(dx,dy){angle-=dx*.008;elevation=clamp(elevation+dy*.008,.08,Math.PI/2-.025);}
    function pan(dx,dy){
        const scale=(camera.top-camera.bottom)/Math.max(1,host.clientHeight);
        target.addScaledVector(new T.Vector3().setFromMatrixColumn(camera.matrixWorld,0),-dx*scale);
        target.addScaledVector(new T.Vector3().setFromMatrixColumn(camera.matrixWorld,1),dy*scale);
    }
    function zoom(factor){distance=clamp(distance*factor,Math.min(5,defaultDistance*.25),defaultDistance*3);}
    document.querySelectorAll('[data-camera]').forEach(b=>b.addEventListener('click',()=>{
        switch(b.dataset.camera){
            case 'left':angle-=.35;break;case 'right':angle+=.35;break;
            case 'up':elevation=clamp(elevation+.18,.08,Math.PI/2-.025);break;
            case 'down':elevation=clamp(elevation-.18,.08,Math.PI/2-.025);break;
            case 'pan-left':pan(-60,0);break;case 'pan-right':pan(60,0);break;
            case 'pan-up':pan(0,-60);break;case 'pan-down':pan(0,60);break;
            case 'in':zoom(.85);break;case 'out':zoom(1/.85);break;
            case 'reset':angle=.72;elevation=defaultElevation;distance=defaultDistance;target.set(0,0,0);break;
        }render();
    }));
    const canvas=renderer.domElement,ray=new T.Raycaster(),pointers=new Map();
    canvas.tabIndex=0;
    canvas.setAttribute('aria-label','Virtual HQ camera. Use arrow keys to move the view.');
    const arrowKeys=new Set(['ArrowLeft','ArrowRight','ArrowUp','ArrowDown']);
    const heldKeys=new Set();
    let keyboardFrame=0,previousFrame=0;
    function stopKeyboard(){
        heldKeys.clear();
        if(keyboardFrame)cancelAnimationFrame(keyboardFrame);
        keyboardFrame=0;previousFrame=0;
    }
    function moveKeyboard(time){
        keyboardFrame=0;
        if(!heldKeys.size||document.activeElement!==canvas||document.hidden){stopKeyboard();return;}
        const dt=previousFrame?Math.min((time-previousFrame)/1000,.05):1/60;
        previousFrame=time;
        const dx=Number(heldKeys.has('ArrowRight'))-Number(heldKeys.has('ArrowLeft'));
        const dy=Number(heldKeys.has('ArrowDown'))-Number(heldKeys.has('ArrowUp'));
        const length=Math.hypot(dx,dy)||1;
        pan(dx*360*dt/length,dy*360*dt/length);
        render();
        keyboardFrame=requestAnimationFrame(moveKeyboard);
    }
    canvas.addEventListener('keydown',e=>{
        if(!arrowKeys.has(e.key)||e.ctrlKey||e.altKey||e.metaKey||e.shiftKey)return;
        e.preventDefault();
        heldKeys.add(e.key);
        if(!keyboardFrame)keyboardFrame=requestAnimationFrame(moveKeyboard);
    });
    canvas.addEventListener('keyup',e=>{
        if(!arrowKeys.has(e.key))return;
        heldKeys.delete(e.key);
        if(!heldKeys.size)stopKeyboard();
    });
    canvas.addEventListener('blur',stopKeyboard);
    window.addEventListener('blur',stopKeyboard);
    document.addEventListener('visibilitychange',stopKeyboard);
    let dragged=false,origin=null;
    function selectPerson(e){
        const r=canvas.getBoundingClientRect();
        ray.setFromCamera(new T.Vector2((e.clientX-r.left)/r.width*2-1,-(e.clientY-r.top)/r.height*2+1),camera);
        const hit=ray.intersectObjects(people,false)[0];if(hit)roster[hit.object.userData.person]?.click();
    }
    canvas.addEventListener('contextmenu',e=>e.preventDefault());
    canvas.addEventListener('wheel',e=>{e.preventDefault();const delta=e.deltaY*(e.deltaMode===1?16:e.deltaMode===2?host.clientHeight:1);zoom(Math.exp(clamp(delta,-500,500)*.0015));render();},{passive:false});
    canvas.addEventListener('pointerdown',e=>{
        if(e.pointerType==='mouse'&&![0,1,2].includes(e.button))return;
        canvas.focus({preventScroll:true});
        if(!pointers.size){dragged=false;origin={x:e.clientX,y:e.clientY};}
        else dragged=true;
        pointers.set(e.pointerId,{x:e.clientX,y:e.clientY,pan:e.button!==0||e.shiftKey});
        canvas.setPointerCapture(e.pointerId);canvas.classList.add('office-camera-dragging');
    });
    canvas.addEventListener('pointermove',e=>{
        const old=pointers.get(e.pointerId);if(!old)return;
        const next={...old,x:e.clientX,y:e.clientY};
        const dx=next.x-old.x,dy=next.y-old.y;
        if(origin&&Math.hypot(next.x-origin.x,next.y-origin.y)>4)dragged=true;
        if(pointers.size===2){
            const other=[...pointers.entries()].find(([id])=>id!==e.pointerId)[1];
            const before=Math.hypot(old.x-other.x,old.y-other.y),after=Math.hypot(next.x-other.x,next.y-other.y);
            if(before>1&&after>1)zoom(before/after);
            pan(dx/2,dy/2);dragged=true;
        }else if(pointers.size===1&&dragged){if(old.pan||e.shiftKey)pan(dx,dy);else orbit(dx,dy);}
        pointers.set(e.pointerId,next);if(dragged)render();
    });
    function finish(e,select){
        if(!pointers.has(e.pointerId))return;
        const click=select&&!dragged&&pointers.size===1&&e.button===0;
        pointers.delete(e.pointerId);
        if(canvas.hasPointerCapture(e.pointerId))canvas.releasePointerCapture(e.pointerId);
        if(!pointers.size){canvas.classList.remove('office-camera-dragging');origin=null;}
        if(click)selectPerson(e);
    }
    canvas.addEventListener('pointerup',e=>finish(e,true));
    canvas.addEventListener('pointercancel',e=>finish(e,false));
    canvas.addEventListener('lostpointercapture',e=>finish(e,false));
    new ResizeObserver(render).observe(host);render();
    const reduced=matchMedia('(prefers-reduced-motion: reduce)');
    const vertical=new T.Vector3(0,1,0);
    function segment(mesh,a,b){
        const delta=new T.Vector3().subVectors(b,a);
        mesh.position.copy(a).addScaledVector(delta,.5);
        mesh.quaternion.setFromUnitVectors(vertical,delta.clone().normalize());
        mesh.scale.y=delta.length()/(mesh.geometry.parameters.length+2*mesh.geometry.parameters.radius);
    }
    function pose(character,t,animated){
        const {upper,headJoint,index,arms,status}=character;
        const phase=index*1.73, clock=animated?t+phase:0;
        const wave=(speed,offset=0)=>animated?Math.sin(clock*speed+offset):0;
        const working=status==='Working',waiting=status==='Waiting',idle=status==='Idle';
        const blocked=status==='Blocked',error=status==='Error';
        const mouseMode=working&&animated&&Math.sin(clock*.45)>.65;
        upper.rotation.x=(working?-.07:idle?.055:0)+wave(1.6)*.018;
        upper.rotation.y=waiting?wave(.75)*.09:wave(.65)*.025;
        headJoint.rotation.y=waiting?wave(.85)*.38:idle?wave(.55)*.22:working?wave(.65)*.065:wave(.5)*.045;
        headJoint.rotation.x=working?.09+wave(1.1)*.045:blocked?.12:error?.18:wave(.8)*.035;
        for(const {side,shoulder,upperArm,forearm,hand} of arms){
            const typing=working&&!(mouseMode&&side===1);
            const tap=typing?wave(11,side*1.8)*.023:0;
            const elbow=new T.Vector3(side*.29,.22,-.19);
            const end=working?new T.Vector3(mouseMode&&side===1?.45:side*.16,.43+tap,-.73+(mouseMode&&side===1?wave(2)*.04:wave(3,side)*.025)):new T.Vector3(side*.20,.02+wave(1.2,side)*.009,-.28);
            if(!working)elbow.set(side*.30,.17,-.04);
            segment(upperArm,shoulder,elbow);segment(forearm,elbow,end);hand.position.copy(end);
        }
    }
    for(const character of moving)pose(character,0,false);
    render();
    let last=0;
    reduced.addEventListener('change',()=>{if(reduced.matches){for(const character of moving)pose(character,0,false);renderer.render(scene,camera);}});
    renderer.setAnimationLoop(time=>{
        if(reduced.matches||document.hidden||!moving.length||time-last<33)return;
        last=time;
        for(const character of moving)pose(character,time*.001,true);
        renderer.render(scene,camera);
    });
    document.getElementById('office-3d').classList.add('office-3d-ready');
    message.hidden=true;
}
initialize().catch(()=>{message.hidden=false;message.textContent='3D preview unavailable. Use the employee list below.';document.querySelectorAll('[data-camera]').forEach(b=>b.disabled=true);});
