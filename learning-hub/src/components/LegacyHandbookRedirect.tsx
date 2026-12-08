import React,{useEffect} from 'react';
import useBaseUrl from '@docusaurus/useBaseUrl';
import days from '../../.generated/days.json';
export default function LegacyHandbookRedirect({destination:route}:{destination?:{slug:string;tab:string}}){
 const {slug,tab}=route??{};
 const base=useBaseUrl('/');
 const destination=base+(slug&&days.some(d=>d.slug===slug)?'?day='+encodeURIComponent(slug)+'&tab='+tab:'');
 useEffect(()=>{const anchor=window.location.hash.slice(1);window.location.replace(destination+(anchor&&slug?'&anchor='+encodeURIComponent(decodeURIComponent(anchor)):''))},[destination,slug]);
 return <p>Continue to <a href={destination}>Relay Learning Hub</a>.</p>;
}
