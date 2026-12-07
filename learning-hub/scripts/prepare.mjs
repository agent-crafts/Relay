import {cpSync,readFileSync,writeFileSync,mkdirSync,readdirSync,existsSync,rmSync} from 'node:fs';
import {resolve,join} from 'node:path';
const source=resolve('../docs/handbook'),target=resolve('.generated/handbook');
rmSync(target,{recursive:true,force:true});mkdirSync(target,{recursive:true});
cpSync(source,target,{recursive:true,filter:p=>!p.endsWith('AGENTS.md')});
const outline=readFileSync(join(source,'outline.md'),'utf8');
const days=[];
const lessonTarget=resolve('static/lesson-content');rmSync(lessonTarget,{recursive:true,force:true});mkdirSync(lessonTarget,{recursive:true});
for(const match of outline.matchAll(/^\| (\d\d) \| \[([^\]]+)\]\((day[^/]+)\/README\.md\).*?\| ([^|]+) \|/gm)){
 const [,number,title,slug,status]=match;const dir=join(source,slug);const mapPath=join(dir,'knowledge-map.json');const map=existsSync(mapPath)?JSON.parse(readFileSync(mapPath,'utf8')):null;
 if(map){const ids=new Set();for(const g of map.groups)for(const c of g.concepts){if(ids.has(c.id)||!c.definition||!existsSync(join(dir,c.source.file)))throw Error('Invalid concept '+c.id);ids.add(c.id);if(c.source.anchor){const headings=readFileSync(join(dir,c.source.file),'utf8').split('\n').filter(l=>/^#+ /.test(l)).map(l=>l.replace(/^#+ /,'').toLowerCase().replace(/[^\p{L}\p{N} _-]/gu,'').replace(/ /g,'-'));if(!headings.includes(c.source.anchor))throw Error('Missing anchor '+c.source.anchor);}}for(const e of map.relationships)if(!ids.has(e.from)||!ids.has(e.to))throw Error('Invalid edge');for(const v of map.visuals)if(!existsSync(join(dir,v.file))||v.concepts.some(id=>!ids.has(id)))throw Error('Invalid visual');}
 days.push({number,title,slug,status:status.trim(),map});
 for(const [file,id] of [['README.md','theory'],['Lab.md','lab'],['assessment.md','assessment']]){const p=join(target,slug,file);if(existsSync(p)){let body=readFileSync(p,'utf8');body=body.replace(/^---\n[\s\S]*?\n---\n/,'');writeFileSync(p,'---\nid: '+id+'\nslug: /'+slug+'/'+id+'\n---\n'+body);const lessonDir=join(lessonTarget,slug);mkdirSync(lessonDir,{recursive:true});writeFileSync(join(lessonDir,id+'.md'),body.replace(/^(?:\[[^\]\n]+\]\([^\)\n]+\)(?:\s*·\s*\[[^\]\n]+\]\([^\)\n]+\))*\s*\n)+/m,match=>{const links=[...match.matchAll(/\[([^\]]+)\]\(([^)]+)\)/g)];return links.length>0&&links.every(([,label,href])=>/^(theory|lab|handbook index|progress outline|progress tracker)$/i.test(label)&&/^(?:\.\.\/outline\.md|\.\.\/README\.md|README\.md|Lab\.md|assessment\.md)$/.test(href))?'':match}));}}
 if(existsSync(join(dir,'images')))cpSync(join(dir,'images'),join(lessonTarget,slug,'images'),{recursive:true});
 if(map)for(const v of map.visuals){const dest=resolve('static/visuals',slug,v.file);mkdirSync(resolve(dest,'..'),{recursive:true});cpSync(join(dir,v.file),dest);}
}
if(days.length!==21)throw Error('Expected 21 handbook days');
mkdirSync('.generated',{recursive:true});writeFileSync('.generated/days.json',JSON.stringify(days));console.log('Validated '+days.length+' days');
