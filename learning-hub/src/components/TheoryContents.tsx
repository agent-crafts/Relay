import React,{useEffect,useRef,useState} from 'react';
type Heading={id:string;title:string;level:number};
export default function TheoryContents({slug,onBack,onAnchor}:{slug:string;onBack:()=>void;onAnchor:(anchor:string)=>void}){
 const toc=useRef<HTMLElement>(null);
 const [headings,setHeadings]=useState<Heading[]>([]),[active,setActive]=useState('');
 useEffect(()=>{
  const workspace=document.querySelector<HTMLElement>('.studio .workspace');
  if(!workspace)return;
  let nodes:HTMLElement[]=[];
  const spy=()=>{
   const top=workspace.getBoundingClientRect().top+Math.min(100,workspace.clientHeight*0.2);
   let current=nodes[0]?.id??'';
   for(const node of nodes){if(node.getBoundingClientRect().top<=top)current=node.id;else break;}
   if(workspace.scrollTop>0&&workspace.scrollHeight-workspace.clientHeight-workspace.scrollTop<=2)current=nodes[nodes.length-1]?.id??current;
   setActive(current);
  };
  const resize=new ResizeObserver(spy);
  resize.observe(workspace);
  const collect=()=>{nodes=Array.from(workspace.querySelectorAll<HTMLElement>('.lesson-document h2[id],.lesson-document h3[id],.lesson-document h4[id]'));resize.disconnect();resize.observe(workspace);const article=workspace.querySelector('.lesson-document');if(article)resize.observe(article);setHeadings(nodes.map(n=>({id:n.id,title:n.textContent??'',level:Number(n.tagName.slice(1))})));spy()};
  const observer=new MutationObserver(collect);observer.observe(workspace,{childList:true,subtree:true,characterData:true});
  workspace.addEventListener('scroll',spy,{passive:true});window.addEventListener('resize',spy);collect();
  return()=>{observer.disconnect();resize.disconnect();workspace.removeEventListener('scroll',spy);window.removeEventListener('resize',spy)};
 },[slug]);
 useEffect(()=>{
  const button=toc.current?.querySelector<HTMLElement>('[aria-current="location"]');
  const scroll=toc.current?.closest<HTMLElement>('.sidebar-scroll');
  if(!button||!scroll)return;
  const item=button.getBoundingClientRect(),viewport=scroll.getBoundingClientRect();
  if(item.top<viewport.top+8)scroll.scrollTop+=item.top-viewport.top-8;
  else if(item.bottom>viewport.bottom-8)scroll.scrollTop+=item.bottom-viewport.bottom+8;
 },[active,headings]);
 return <section ref={toc} className="theory-contents" aria-label="Theory table of contents"><button type="button" className="toc-back" onClick={onBack}>← Back to curriculum</button><div className="path-heading"><h3>On this page</h3></div>{headings.length===0?<p className="toc-empty">No section headings available yet.</p>:headings.map(h=><button type="button" key={h.id} className="toc-heading" data-level={h.level} aria-current={active===h.id?'location':undefined} onClick={()=>{setActive(h.id);onAnchor(h.id)}}>{h.title}</button>)}</section>;
}
