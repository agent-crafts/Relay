// Parse the handbook's explicit assessment format; never infer answer keys.
export function parseAssessment(markdown){
 const source=markdown.replace(/\r\n/g,'\n');
 const headings=[...source.matchAll(/^## Question (\d+) — (Single choice|Multiple select)\s*$/gm)];
 if(!headings.length)return null;
 const keyStart=source.indexOf('\n## Correct Answers and Explanations');
 if(keyStart<0)throw Error('Missing assessment answer key');
 const keys=new Map();
 for(const row of source.slice(keyStart).matchAll(/^\|\s*(\d+)\s*\|\s*\*\*([A-D](?:,\s*[A-D])*)\*\*\s*\|\s*(.+?)\s*\|\s*$/gm)){
  const id=Number(row[1]);if(keys.has(id))throw Error('Duplicate answer key '+id);
  keys.set(id,{correct:row[2].split(',').map(x=>x.trim()),explanation:row[3]});
 }
 const questions=headings.map((h,i)=>{
  const id=Number(h[1]),type=h[2]==='Single choice'?'single':'multiple';
  const body=source.slice(h.index+h[0].length,headings[i+1]?.index??keyStart).trim();
  const matches=[...body.matchAll(/^- \*\*([A-D])\.\*\* (.+)$/gm)];
  const options=matches.map(m=>({id:m[1],text:m[2]}));
  const prompt=body.slice(0,matches[0]?.index??0).trim();
  const key=keys.get(id);
  if(id!==i+1||!prompt||options.map(o=>o.id).join('')!=='ABCD'||!key||new Set(key.correct).size!==key.correct.length||!key.explanation||(type==='single'?key.correct.length!==1:key.correct.length<2||key.correct.length>3))throw Error('Invalid assessment question '+id);
  return {id,type,prompt,options,...key};
 });
 if(keys.size!==questions.length)throw Error('Assessment key count mismatch');
 const intro=source.slice(0,headings[0].index).replace(/^# .*\n/,'').trim();
 return {version:1,intro,questions};
}
export function scoreAssessment(questions,answers){
 return questions.filter(q=>{const selected=answers[q.id]??[];return selected.length===q.correct.length&&q.correct.every(a=>selected.includes(a));}).length;
}
