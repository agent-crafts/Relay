import type {Root, RootContent, Element} from 'hast';

export function nodeText(node: Root | RootContent): string {
 if(node.type==='text')return node.value;
 return 'children' in node ? node.children.map(nodeText).join('') : '';
}

const labels: Record<string,string>={note:'Note',tip:'Tip',important:'Important',warning:'Warning',caution:'Caution'};

// Run after sanitization: only fixed, trusted markup is generated.
export function lessonAlerts(){
 return (tree:Root)=>{
  function visit(parent:Root|Element){
   for(const node of parent.children){
    if(node.type!=='element')continue;
    if(node.tagName==='blockquote'){
     const paragraph=node.children.find(child=>child.type==='element'&&child.tagName==='p');
     if(paragraph?.type==='element'){
      const first=paragraph.children[0];
      if(first?.type==='text'){
       const match=/^\[!(NOTE|TIP|IMPORTANT|WARNING|CAUTION)\](?:\r?\n|[ \t]+|$)/.exec(first.value);
       if(match){
        const kind=match[1].toLowerCase();
        first.value=first.value.slice(match[0].length);
        node.properties.className=['lesson-alert','lesson-alert-'+kind];
        node.children.unshift({type:'element',tagName:'div',properties:{className:['lesson-alert-title']},children:[{type:'text',value:labels[kind]}]});
       }
      }
     }
    }
    visit(node);
   }
  }
  visit(tree);
 };
}
