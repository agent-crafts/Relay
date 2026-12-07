import React,{useEffect,useRef,useState} from 'react';

export default function CodeBlock({children,...props}:React.ComponentPropsWithoutRef<'pre'>){
 const ref=useRef<HTMLPreElement>(null);
 const [message,setMessage]=useState('');
 useEffect(()=>{if(!message)return;const timer=window.setTimeout(()=>setMessage(''),2200);return()=>window.clearTimeout(timer)},[message]);
 const code=React.Children.toArray(children).find(child=>React.isValidElement<{className?:string}>(child)&&child.type==='code');
 const language=React.isValidElement<{className?:string}>(code)?code.props.className?.match(/(?:^|\s)language-([^\s]+)/)?.[1]:undefined;
 async function copy(){setMessage('');try{await navigator.clipboard.writeText(ref.current?.textContent??'');setMessage('Copied!')}catch{setMessage('Copy failed')}}
 return <div className="lesson-code-block"><div className="lesson-code-header"><span>{language==='csharp'?'C#':language??'Text'}</span><button type="button" className="lesson-copy-icon" aria-label="Copy code" title="Copy code" onClick={copy}><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true"><rect x="8" y="8" width="12" height="12" rx="2"/><path d="M16 8V6a2 2 0 0 0-2-2H6a2 2 0 0 0-2 2v8a2 2 0 0 0 2 2h2"/></svg></button></div><pre {...props} ref={ref}>{children}</pre>{message&&<div className="lesson-copy-toast" role="status">{message}</div>}</div>;
}
