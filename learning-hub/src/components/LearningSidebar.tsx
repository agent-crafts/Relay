import useBaseUrl from '@docusaurus/useBaseUrl';
import React from 'react';
import sections from '../../.generated/sidebar.json';
import days from '../../.generated/days.json';
type Day=typeof days[number];
export default function LearningSidebar({day,onSelect,onHome}:{day:Day|null;onHome:()=>void;onSelect:(day:Day)=>void}){
 const base=useBaseUrl("/");
 return <nav aria-label="Learning path" className="days"><a className="brand" href={base} onClick={e=>{if(!e.ctrlKey&&!e.metaKey&&!e.shiftKey&&!e.altKey){e.preventDefault();onHome()}}}><span className="brand-mark">R</span><div><strong>Relay</strong><small>Learning Hub</small></div></a><button type="button" className="handbook-nav" aria-current={!day?"page":undefined} onClick={onHome}><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.6" aria-hidden="true"><path d="M12 6C8 3 4 4 2 5v15c4-2 7-1 10 1 3-2 6-3 10-1V5c-2-1-6-2-10 1v15"/></svg><strong>Handbook</strong></button><div className="sidebar-scroll">{sections.map(section=><section className="sidebar-section" key={section.id} aria-labelledby={'sidebar-'+section.id}><div className="path-heading"><h3 id={'sidebar-'+section.id}>{section.title}</h3></div><div className="sidebar-items">{section.days.map(number=>{const d=days.find(d=>d.number===number)!;return <button type="button" key={d.number} aria-current={d.number===day?.number?'page':undefined} onClick={()=>onSelect(d)}><span className="day-number">{d.number}</span><div><strong>{d.title}</strong>{d.status.trim().toLowerCase()!=='complete'&&<small className="day-status" data-status={d.status.trim().toLowerCase()}>{d.status}</small>}</div></button>})}</div></section>)}</div></nav>
}
