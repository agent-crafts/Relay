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
    const tree = document.querySelector('[data-schema-tree]');
    const raw = document.querySelector('[data-schema-raw]');
    const controls = document.querySelector('[data-schema-controls]');
    const actions = document.querySelector('[data-schema-tree-actions]');
    // Use the original JSON tokens rather than parsing numbers into JS doubles.
    const lex = /"(?:\\.|[^"\\])*"|-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?|true|false|null|[{}\[\],:]/g;
    const parts = source.match(lex) || [];
    let cursor = 0;
    function token(value, kind) {
        const span = document.createElement('span');
        span.className = 'schema-token-' + kind;
        span.textContent = value;
        return span;
    }
    function node(key, depth) {
        const value = parts[cursor++];
        const container = value === '{' || value === '[';
        const label = document.createDocumentFragment();
        if (key !== null) label.append(token(key, 'key'), document.createTextNode(': '));
        if (!container) {
            const row = document.createElement('div');
            row.className = 'schema-tree-leaf';
            row.append(label, token(value, value.startsWith('"') ? 'string' : /^(true|false|null)$/.test(value) ? 'literal' : 'number'));
            return row;
        }
        const details = document.createElement('details');
        const summary = document.createElement('summary');
        const children = document.createElement('div');
        children.className = 'schema-tree-children';
        const end = value === '{' ? '}' : ']';
        let count = 0;
        while (cursor < parts.length && parts[cursor] !== end) {
            let childKey;
            if (value === '{') { childKey = parts[cursor++]; cursor++; }
            else childKey = String(count);
            children.append(node(childKey, depth + 1));
            count++;
            if (parts[cursor] === ',') cursor++;
        }
        cursor++;
        const meta = document.createElement('span');
        meta.className = 'schema-tree-meta';
        meta.textContent = value + end + ' · ' + count + (value === '{' ? ' properties' : ' items');
        summary.append(label, meta);
        details.append(summary, children);
        details.open = depth < 2;
        return details;
    }
    if (tree && raw && controls && actions && parts.length <= 30000) {
        try {
            tree.append(node(null, 0));
            const modes = controls.querySelectorAll('[data-schema-mode]');
            function show(mode) {
                tree.hidden = mode !== 'tree';
                actions.hidden = mode !== 'tree';
                raw.hidden = mode !== 'raw';
                for (const button of modes) button.setAttribute('aria-pressed', String(button.dataset.schemaMode === mode));
            }
            for (const button of modes) button.addEventListener('click', () => show(button.dataset.schemaMode));
            actions.querySelector('[data-schema-expand]').addEventListener('click', () => {
                for (const item of tree.querySelectorAll('details')) item.open = true;
            });
            actions.querySelector('[data-schema-collapse]').addEventListener('click', () => {
                for (const item of tree.querySelectorAll('details')) item.open = false;
            });
            controls.hidden = false;
            show('tree');
        } catch {
            tree.replaceChildren();
            raw.hidden = false;
        }
    }
    // Line numbers are visual only; copying always uses the original source.
    if (raw) {
        const rows = document.createDocumentFragment();
        let row = document.createElement('span');
        row.className = 'schema-code-line';
        for (const child of [...code.childNodes]) {
            if (child.nodeType !== Node.TEXT_NODE) { row.append(child); continue; }
            const segments = child.textContent.split('\n');
            segments.forEach((segment, index) => {
                if (index) { rows.append(row); row = document.createElement('span'); row.className = 'schema-code-line'; }
                row.append(document.createTextNode(segment));
            });
        }
        rows.append(row);
        code.replaceChildren(rows);
        raw.classList.add('schema-numbered');
    }
    copy.disabled = false;
    copy.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(source);
            status.textContent = 'Copied!';
        } catch {
            status.textContent = 'Copy failed. Switch to Raw and select the JSON manually.';
        }
    });
})();
