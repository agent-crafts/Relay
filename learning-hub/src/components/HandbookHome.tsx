import React from 'react';
import useBaseUrl from '@docusaurus/useBaseUrl';
import days from '../../.generated/days.json';
import sections from '../../.generated/sidebar.json';
import intro from '../../.generated/handbook-home.json';
type Day=typeof days[number];
export default function HandbookHome({onSelect}:{onSelect:(day:Day)=>void}){
 const base=useBaseUrl('/');
 const complete=days.filter(d=>d.status.toLowerCase()==='complete').length;
 const next=days.find(d=>d.status.toLowerCase()==='in progress')??days.find(d=>d.status.toLowerCase()!=='complete')??days[0];
 return <article className="handbook-home"><small className="eyebrow">AI-NATIVE ENGINEERING</small><h1>{intro.title}</h1><p className="subtitle">{intro.description}</p><div className="handbook-stats">{[[days.length,'Chapters'],[sections.length,'Learning sections'],[complete+' / '+days.length,'Theory complete']].map(([value,label])=><div key={label}><strong>{value}</strong><small>{label}</small></div>)}</div><button className="handbook-continue" onClick={()=>onSelect(next)}>Continue learning · {next.title} →</button><h2>Learning journey</h2><div className="handbook-sections">{sections.map(section=><section key={section.id}><h3>{section.title}</h3>{section.days.map(number=>{const day=days.find(d=>d.number===number)!;return <button key={number} onClick={()=>onSelect(day)}><span className="day-number">{number}</span><span>{day.title}</span><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true" style={{marginLeft:"auto",flexShrink:0,color:"var(--muted)"}}><path d="m9 18 6-6-6-6"/></svg></button>})}</section>)}</div><h2>Shared resources</h2><div className="handbook-resources">{[['Glossary','glossary.md'],['References','references.md'],['Progress tracker','outline.md']].map(([label,file])=><a key={file} href={base+file} target="_blank" rel="noopener noreferrer">{label} ↗</a>)}<a href="https://github.com/agent-crafts/Relay/blob/main/docs/agentic-foundation.md" target="_blank" rel="noopener noreferrer">Relay foundation ↗</a></div></article>
}
