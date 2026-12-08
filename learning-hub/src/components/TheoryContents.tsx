import React,{useEffect,useState} from 'react';
type Heading={id:string;title:string;level:number};
export default function TheoryContents({slug,onBack,onAnchor}:{slug:string;onBack:()=>void;onAnchor:(anchor:string)=>void}){
 const [headings,setHeadings]=useState<Heading[]>([]),[active,setActive]=useState('');
 useEffect(()=>{
  const workspace=document.querySelector<HTMLElement>('.studio .workspace');
  if(!workspace)return;
  let nodes:HTMLElement[]=[];
  const spy=()=>{const top=workspace.getBoundingClientRect().top+40;let current=nodes[0]?.id??'';for(const node of nodes){if(node.getBoundingClientRect().top<=top)current=node.id;else break;}setActive(current)};
  const collect=()=>{nodes=Array.from(workspace.querySelectorAll<HTMLElement>('.lesson-document h2[id],.lesson-document h3[id],.lesson-document h4[id]'));setHeadings(nodes.map(n=>({id:n.id,title:n.textContent??'',level:Number(n.tagName.slice(1))})));spy()};
  const observer=new MutationObserver(collect);observer.observe(workspace,{childList:true,subtree:true,characterData:true});
  workspace.addEventListener('scroll',spy,{passive:true});window.addEventListener('resize',spy);collect();
  return()=>{observer.disconnect();workspace.removeEventListener('scroll',spy);window.removeEventListener('resize',spy)};
 },[slug]);
 return <section className="theory-contents" aria-label="Theory table of contents"><button type="button" className="toc-back" onClick={onBack}>← Back to curriculum</button><div className="path-heading"><h3>On this page</h3></div>{headings.length===0?<p className="toc-empty">No section headings available yet.</p>:headings.map(h=><button type="button" key={h.id} className="toc-heading" data-level={h.level} aria-current={active===h.id?'location':undefined} onClick={()=>{setActive(h.id);onAnchor(h.id)}}>{h.title}</button>)}</section>;
}
