import test from 'node:test';
import assert from 'node:assert/strict';
import {mkdtempSync,mkdirSync,writeFileSync,rmSync} from 'node:fs';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {resolveRepositoryLinks} from './link-resolver.mjs';
test('projects repository links without modifying internal links, images or code',()=>{
 const root=mkdtempSync(join(tmpdir(),'yumes-links-'));
 try{
 const source=join(root,'learning-hub','handbook');mkdirSync(source,{recursive:true});
 const file=join(source,'README.md');
 for(const p of [file,join(source,'Lab.md'),join(source,'AGENTS.md'),join(root,'Program.cs')])writeFileSync(p,'');
 const options={file,source,repoRoot:root};
 const input='[code](../../Program.cs#L2) [lab](Lab.md) [rules](AGENTS.md) [anchor](#hello) [web](https://example.com)\n\n`[example](missing.md)`\n\n![image](images/a.svg)';
 const output=resolveRepositoryLinks(input,options);
 assert.equal(output,input.replace('../../Program.cs#L2','https://github.com/agent-crafts/YuMes/blob/main/Program.cs#L2').replace('(AGENTS.md)','(https://github.com/agent-crafts/YuMes/blob/main/learning-hub/handbook/AGENTS.md)'));
 assert.throws(()=>resolveRepositoryLinks('[missing](missing.md)',options),/Missing link destination/);
 }finally{rmSync(root,{recursive:true,force:true})}
});
