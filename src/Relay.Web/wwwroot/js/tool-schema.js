(() => {
    const code = document.querySelector('[data-schema-json]');
    const copy = document.querySelector('[data-schema-copy]');
    const status = document.querySelector('[data-schema-copy-status]');
    if (!code || !copy || !status) return;
    const source = code.textContent;
    const tokens = /"(?:\\.|[^"\\])*"(\s*:)?|-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?|\b(?:true|false|null)\b/g;
    const fragment = document.createDocumentFragment();
    let offset = 0;
    for (const match of source.matchAll(tokens)) {
        fragment.append(document.createTextNode(source.slice(offset, match.index)));
        const span = document.createElement('span');
        const value = match[0];
        const suffix = match[1] || '';
        span.className = 'schema-token-' + (suffix ? 'key' : value.startsWith('"') ? 'string' : /^(true|false|null)$/.test(value) ? 'literal' : 'number');
        span.textContent = suffix ? value.slice(0, -suffix.length) : value;
        fragment.append(span);
        if (suffix) fragment.append(document.createTextNode(suffix));
        offset = match.index + value.length;
    }
    fragment.append(document.createTextNode(source.slice(offset)));
    code.replaceChildren(fragment);
    copy.disabled = false;
    copy.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(source);
            status.textContent = 'Copied!';
        } catch {
            status.textContent = 'Copy failed. Select the JSON to copy manually.';
        }
    });
})();
