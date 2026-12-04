// Static architectural scene. No operational events or user data are transmitted.
const host = document.getElementById('office-scene');
const message = document.getElementById('office-scene-message');
const roster = [...document.querySelectorAll('[data-office-person]')];
async function initialize() {
    const T = await import('https://cdn.jsdelivr.net/npm/three@0.170.0/build/three.module.js');
    const scene = new T.Scene();
    scene.background = new T.Color(0xdce5df);
    const camera = new T.PerspectiveCamera(42, 1, .1, 150);
    const renderer = new T.WebGLRenderer({ antialias:true });
    renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
    renderer.shadowMap.enabled = true;
    renderer.shadowMap.type = T.PCFSoftShadowMap;
    host.append(renderer.domElement);
    scene.add(new T.HemisphereLight(0xffffff,0x82917c,2.1));
    const sun = new T.DirectionalLight(0xfff2dc,3);
    sun.position.set(-8,18,10); sun.castShadow=true;
    sun.shadow.mapSize.set(2048,2048);
    Object.assign(sun.shadow.camera,{left:-17,right:17,top:17,bottom:-17,near:.5,far:50});
    sun.shadow.bias=-.0005; scene.add(sun);
    const material = (color, extra={}) => new T.MeshStandardMaterial({color,roughness:.75,...extra});
    const wood=material(0xb68e61), wall=material(0xf5f4ed), frame=material(0x405b50), metal=material(0x46534f), screen=material(0x172f37,{emissive:0x173c48,emissiveIntensity:.5});
    const glass=material(0xadd4d4,{transparent:true,opacity:.23,depthWrite:false});
    function mesh(geometry,mat,x,y,z,parent=scene) {
        const m=new T.Mesh(geometry,mat);m.position.set(x,y,z);m.castShadow=true;m.receiveShadow=true;parent.add(m);return m;
    }
    const box=(w,h,d,mat,x,y,z,parent)=>mesh(new T.BoxGeometry(w,h,d),mat,x,y,z,parent);
    const sphere=(r,mat,x,y,z,parent)=>mesh(new T.SphereGeometry(r,20,12),mat,x,y,z,parent);
    const cylinder=(r,h,mat,x,y,z,parent)=>mesh(new T.CylinderGeometry(r,r,h,16),mat,x,y,z,parent);
    box(22,.35,16,frame,0,-.2,0);
    box(21.7,.12,15.7,material(0xd4c9b6),0,0,0);
    const rooms=[[-6,-4,9,6,0xded6c4],[5,-4,10,6,0xcbd9cd],[-6,3.5,9,6,0xcbd8dc],[5,3.5,10,6,0xd9d1df]];
    for(const [x,z,w,d,color] of rooms){
        box(w,.06,d,material(color),x,.09,z);
        box(w,1.65,.13,wall,x,.88,z-d/2);
        box(.13,1.65,d,wall,x-w/2,.88,z);
        box(w,.13,.13,frame,x,1.76,z-d/2);
        // Glass frontage with an open doorway.
        box(w*.58,1.6,.06,glass,x-w*.21,.9,z+d/2);
        for(const dx of [-w/2,w*.08]) box(.07,1.7,.09,frame,x+dx,.9,z+d/2);
        box(w*.58,.07,.09,frame,x-w*.21,1.75,z+d/2);
    }
    function plant(x,z){
        cylinder(.24,.4,material(0xc6aa8e),x,.27,z);
        for(let i=0;i<5;i++){const a=i*2.4;const leaf=sphere(.25,material(0x477b50),x+Math.cos(a)*.19,.65+i*.035,z+Math.sin(a)*.19);leaf.scale.set(.7,1.5,.7);}
    }
    for(const [x,z] of [[-10,-7],[9,-7],[-10,6],[9,6],[0,-7]])plant(x,z);
    const people=[];
    function workstation(x,z,index){
        const g=new T.Group();g.position.set(x,0,z);scene.add(g);
        box(2.05,.13,.95,wood,0,1.02,0,g);
        for(const a of [-.86,.86])for(const b of [-.34,.34])box(.08,.95,.08,metal,a,.53,b,g);
        box(.8,.48,.09,metal,0,1.43,-.27,g);box(.73,.41,.025,screen,0,1.43,-.213,g);
        box(.07,.18,.07,metal,0,1.16,-.27,g);box(.32,.04,.23,metal,0,1.1,-.27,g);
        box(.58,.035,.2,wall,0,1.105,.22,g);cylinder(.09,.15,wall,.78,1.16,.12,g);
        box(.7,.13,.7,metal,0,.64,1.05,g);box(.7,.66,.13,metal,0,.99,1.38,g);cylinder(.08,.52,metal,0,.33,1.05,g);
        const person=new T.Group();person.position.set(0,0,.95);g.add(person);
        const skin=material([0xc58e68,0xe1b18b,0x986447,0xd6a17d,0xb97d58,0xe5ba97][index]);
        const shirt=material([0x356c57,0x405e88,0x94684b,0x657b52,0x59617c,0x8c536c][index]);
        const pants=material(0x34434a), hair=material(0x382b25);
        const torso=mesh(new T.CapsuleGeometry(.23,.38,5,12),shirt,0,1.03,0,person);torso.scale.set(1,1,.7);
        cylinder(.09,.15,skin,0,1.39,0,person);
        const head=sphere(.21,skin,0,1.58,0,person);head.scale.set(.88,1.12,.92);
        const cap=sphere(.215,hair,0,1.67,.035,person);cap.scale.set(.94,.65,.95);
        for(const side of [-1,1]){
            const arm=mesh(new T.CapsuleGeometry(.085,.29,4,8),shirt,side*.27,1.06,-.13,person);arm.rotation.x=-.9;
            sphere(.085,skin,side*.27,.98,-.38,person);
            const thigh=mesh(new T.CapsuleGeometry(.105,.3,4,8),pants,side*.13,.66,-.2,person);thigh.rotation.x=Math.PI/2;
            box(.17,.43,.18,pants,side*.13,.42,-.39,person);box(.19,.13,.32,metal,side*.13,.17,-.47,person);
        }
        person.traverse(o=>{if(o.isMesh){o.userData.person=index;people.push(o);}});
        const canvas=document.createElement('canvas');canvas.width=256;canvas.height=64;
        const ctx=canvas.getContext('2d');ctx.fillStyle='#183b2a';ctx.fillRect(0,0,256,64);ctx.fillStyle='white';ctx.font='bold 24px sans-serif';ctx.textAlign='center';ctx.fillText(roster[index].dataset.name,128,27);ctx.font='18px sans-serif';ctx.fillText(roster[index].dataset.status,128,51);
        const label=new T.Sprite(new T.SpriteMaterial({map:new T.CanvasTexture(canvas),depthTest:false}));label.position.set(x,2.3,z+.95);label.scale.set(2.5,.625,1);scene.add(label);
    }
    [[-6,-4],[3,-4],[7,-4],[-6,3],[3,3],[7,3]].forEach(([x,z],i)=>workstation(x,z,i));
    // Shared meeting table in the central corridor.
    box(2.6,.12,2.4,wood,0,.94,0);
    for(const x of [-.9,.9])box(.12,.88,1.7,metal,x,.48,0);
    for(const z of [-1.65,1.65])for(const x of [-.65,.65]){box(.6,.12,.6,metal,x,.56,z);box(.6,.6,.1,metal,x,.88,z+Math.sign(z)*.27);cylinder(.07,.46,metal,x,.3,z);}
    let angle=.72, distance=29;
    function render(){const w=host.clientWidth,h=host.clientHeight;if(!w||!h)return;renderer.setSize(w,h,false);camera.aspect=w/h;camera.updateProjectionMatrix();const r=distance*Math.max(1,.95/camera.aspect);camera.position.set(Math.sin(angle)*r,r*.78,Math.cos(angle)*r);camera.lookAt(0,0,0);renderer.render(scene,camera);}
    document.querySelectorAll('[data-camera]').forEach(b=>b.addEventListener('click',()=>{switch(b.dataset.camera){case 'left':angle-=.35;break;case 'right':angle+=.35;break;case 'in':distance=Math.max(12,distance-3);break;case 'out':distance=Math.min(45,distance+3);break;case 'reset':angle=.72;distance=29;break;}render();}));
    const ray=new T.Raycaster();
    renderer.domElement.addEventListener('click',e=>{const r=renderer.domElement.getBoundingClientRect();ray.setFromCamera(new T.Vector2((e.clientX-r.left)/r.width*2-1,-(e.clientY-r.top)/r.height*2+1),camera);const hit=ray.intersectObjects(people,false)[0];if(hit)roster[hit.object.userData.person]?.click();});
    new ResizeObserver(render).observe(host);render();
    document.getElementById('office-3d').classList.add('office-3d-ready');
    message.textContent='3D preview · Rotate or zoom using the controls. Select a character for details.';
}
initialize().catch(()=>{message.textContent='3D preview unavailable. Use the employee list below.';document.querySelectorAll('[data-camera]').forEach(b=>b.disabled=true);});
