import TheoryContents from './TheoryContents';
import useBaseUrl from '@docusaurus/useBaseUrl';
import React from 'react';
import sections from '../../.generated/sidebar.json';
import days from '../../.generated/days.json';
type Day=typeof days[number];
export default function LearningSidebar({day,onSelect,onHome,theory,onBack,onAnchor}:{theory:boolean;onBack:()=>void;onAnchor:(anchor:string)=>void;day:Day|null;onHome:()=>void;onSelect:(day:Day)=>void}){
 const base=useBaseUrl("/");
 return <nav aria-label="Learning path" className="days"><a className="brand" href={base} onClick={e=>{if(!e.ctrlKey&&!e.metaKey&&!e.shiftKey&&!e.altKey){e.preventDefault();onHome()}}}><span className="brand-mark"><img src={base+"img/favicon.svg"} width="36" height="36" alt="" /></span><div><strong>Relay</strong><small>Learning Hub</small></div></a><div className="sidebar-scroll">{theory&&day?<TheoryContents key={day.slug} slug={day.slug} onBack={onBack} onAnchor={onAnchor}/>:sections.map(section=><section className="sidebar-section" key={section.id} aria-labelledby={'sidebar-'+section.id}><div className="path-heading"><h3 id={'sidebar-'+section.id}>{section.title}</h3></div><div className="sidebar-items">{section.days.map(number=>{const d=days.find(d=>d.number===number)!;return <button type="button" key={d.number} aria-current={d.number===day?.number?'page':undefined} onClick={()=>onSelect(d)}><span className="day-number">{d.number}</span><div><strong>{d.title}</strong>{d.status.trim().toLowerCase()!=='complete'&&<small className="day-status" data-status={d.status.trim().toLowerCase()}>{d.status}</small>}</div></button>})}</div></section>)}</div></nav>
}
