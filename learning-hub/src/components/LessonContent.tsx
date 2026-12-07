import React,{useEffect,useState} from 'react';
import useBaseUrl from '@docusaurus/useBaseUrl';
import Markdown from 'react-markdown';
import remarkGfm from 'remark-gfm';
import rehypeRaw from 'rehype-raw';
import rehypeHighlight from 'rehype-highlight';
import CodeBlock from './CodeBlock';
import rehypeSlug from 'rehype-slug';
import rehypeSanitize,{defaultSchema} from 'rehype-sanitize';

export type LessonTab='map'|'theory'|'lab'|'assessment';
const schema={...defaultSchema,tagNames:[...(defaultSchema.tagNames??[]),'details','summary'],attributes:{...defaultSchema.attributes,details:['open']},clobberPrefix:''};
export default function LessonContent({slug,tab,onNavigate}:{slug:string;tab:Exclude<LessonTab,'map'>;onNavigate:(tab:LessonTab,anchor?:string)=>void}){
 const base=useBaseUrl('/');const [body,setBody]=useState<string|null>(null);const [error,setError]=useState(false);
 useEffect(()=>{const controller=new AbortController();setBody(null);setError(false);fetch(base+'lesson-content/'+slug+'/'+tab+'.md',{signal:controller.signal}).then(r=>{if(!r.ok)throw Error('Content unavailable');return r.text()}).then(setBody).catch(e=>{if(e.name!=='AbortError')setError(true)});return()=>controller.abort()},[base,slug,tab]);
 useEffect(()=>{if(body){const anchor=new URLSearchParams(window.location.search).get('anchor');if(anchor)document.getElementById(anchor)?.scrollIntoView()}},[body]);
 if(error)return <p role="alert">This lesson content is not available. <a href={base+'handbook/'+slug+'/'+tab}>Open handbook page</a>.</p>;
 if(body===null)return <p role="status">Loading lesson…</p>;
 return <article className="lesson-document"><Markdown remarkPlugins={[remarkGfm]} rehypePlugins={[rehypeRaw,rehypeSlug,[rehypeSanitize,schema],rehypeHighlight]} components={{
 pre:({node,children,...props})=><CodeBlock {...props}>{children}</CodeBlock>,
 img:({node,src,...props})=><img {...props} src={src&& !/^(https?:|\/|data:)/i.test(src)?base+'lesson-content/'+slug+'/'+src:src}/>,
 a:({node,href,children,...props})=>{const match=href?.match(/^(?:\.\/)?(README\.md|Lab\.md|assessment\.md)(?:#(.*))?$/i);if(match){const target=match[1].toLowerCase()==='readme.md'?'theory':match[1].toLowerCase()==='lab.md'?'lab':'assessment';return <a {...props} href={base+'?day='+slug+'&tab='+target+(match[2]?'&anchor='+encodeURIComponent(match[2]):'')} onClick={e=>{if(!e.ctrlKey&&!e.metaKey&&!e.shiftKey&&!e.altKey){e.preventDefault();onNavigate(target,match[2])}}}>{children}</a>}if(href?.startsWith('#'))return <a {...props} href={href} onClick={e=>{e.preventDefault();onNavigate(tab,decodeURIComponent(href.slice(1)));document.getElementById(decodeURIComponent(href.slice(1)))?.scrollIntoView()}}>{children}</a>;const resolved=href&&!/^(https?:|mailto:|\/)/i.test(href)?new URL(href,'https://github.com/agent-crafts/Relay/blob/feat/learning-hub-foundation/docs/handbook/'+slug+'/').href:href;return <a {...props} href={resolved}>{children}</a>}
 }}>{body}</Markdown></article>
}
