import React,{useEffect,useState} from 'react';
import sections from '../../.generated/sidebar.json';
import days from '../../.generated/days.json';
type Day=typeof days[number];
const storageKey='relay.sidebar.v1';
function initialClosed():string[]{const defaults=sections.filter(s=>s.collapsed).map(s=>s.id);try{const saved=JSON.parse(localStorage.getItem(storageKey)??'null');return Array.isArray(saved)?saved.filter((id):id is string=>typeof id==='string'&&sections.some(s=>s.id===id)):defaults}catch{return defaults}}
export default function LearningSidebar({day,onSelect}:{day:Day;onSelect:(day:Day)=>void}){
 const [closed,setClosed]=useState(initialClosed);
 useEffect(()=>{const active=sections.find(s=>s.days.includes(day.number));if(active)setClosed(prev=>prev.filter(id=>id!==active.id))},[day.number]);
 useEffect(()=>{try{localStorage.setItem(storageKey,JSON.stringify(closed))}catch{}},[closed]);
 return <nav aria-label="Learning path" className="days"><div className="path-heading"><h3>Learning path</h3></div>{sections.map(section=>{const expanded=!closed.includes(section.id);const items=section.days.map(number=>days.find(d=>d.number===number)!);return <section className="sidebar-section" key={section.id}><button type="button" className="sidebar-section-toggle" aria-expanded={expanded} aria-controls={'sidebar-'+section.id} onClick={()=>setClosed(prev=>expanded?[...prev,section.id]:prev.filter(id=>id!==section.id))}><span>{section.title}</span><svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true"><path d={expanded?'m6 9 6 6 6-6':'m9 6 6 6-6 6'}/></svg></button><div id={'sidebar-'+section.id} hidden={!expanded}>{items.map(d=><button type="button" key={d.number} aria-current={d.number===day.number?'page':undefined} onClick={()=>onSelect(d)}><div><strong>{d.title}</strong><small className="day-status" data-status={d.status.trim().toLowerCase()}>{d.status}</small></div></button>)}</div></section>})}</nav>
}
