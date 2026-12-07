import React from 'react';
import sections from '../../.generated/sidebar.json';
import days from '../../.generated/days.json';
type Day=typeof days[number];
export default function LearningSidebar({day,onSelect}:{day:Day;onSelect:(day:Day)=>void}){
 return <nav aria-label="Learning path" className="days"><div className="path-heading"><h3>Learning path</h3></div>{sections.map(section=><section className="sidebar-section" key={section.id} aria-labelledby={'sidebar-'+section.id}><div className="path-heading"><h3 id={'sidebar-'+section.id}>{section.title}</h3></div><div className="sidebar-items">{section.days.map(number=>{const d=days.find(d=>d.number===number)!;return <button type="button" key={d.number} aria-current={d.number===day.number?'page':undefined} onClick={()=>onSelect(d)}><div><strong>{d.title}</strong><small className="day-status" data-status={d.status.trim().toLowerCase()}>{d.status}</small></div></button>})}</div></section>)}</nav>
}
