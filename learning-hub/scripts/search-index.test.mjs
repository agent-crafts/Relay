import {test} from 'node:test';import assert from 'node:assert/strict';import {sections} from './search-index.mjs';
test('section anchors and fenced code',()=>{const result=sections('# Context\nFirst paragraph\n\n```md\n# Not a heading\n```\n\n## Context\nSecond paragraph');assert.deepEqual(result.map(s=>s.anchor),['context','context-1']);assert.match(result[0].body,/Not a heading/);});
