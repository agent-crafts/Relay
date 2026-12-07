import React,{useRef,useState} from 'react';

export default function CodeBlock({children,...props}:React.ComponentPropsWithoutRef<'pre'>){
 const ref=useRef<HTMLPreElement>(null);
 const [message,setMessage]=useState('');
 const code=React.Children.toArray(children).find(child=>React.isValidElement<{className?:string}>(child)&&child.type==='code');
 const language=React.isValidElement<{className?:string}>(code)?code.props.className?.match(/(?:^|\s)language-([^\s]+)/)?.[1]:undefined;
 async function copy(){try{await navigator.clipboard.writeText(ref.current?.textContent??'');setMessage('Copied!')}catch{setMessage('Copy failed')}}
 return <div className="lesson-code-block"><div className="lesson-code-header"><span>{language==='csharp'?'C#':language??'Text'}</span><button type="button" onClick={copy}>Copy code</button><span role="status">{message}</span></div><pre {...props} ref={ref}>{children}</pre></div>;
}
