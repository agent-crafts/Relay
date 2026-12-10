(() => {
    const initialize = code => {
    if (code.dataset.schemaInitialized) return;
    code.dataset.schemaInitialized = 'true';
    const scope = code.closest('.tool-discovery-schema, .studio-profile-panel') || document;
    const copy = scope.querySelector('[data-schema-copy]');
    const status = scope.querySelector('[data-schema-copy-status]');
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
        const raw = code.closest('[data-schema-raw]');
        const controls = scope.querySelector('[data-schema-controls]');
        if (raw && controls) {
            const buttons = controls.querySelectorAll('[data-schema-theme]');
            function setTheme(theme) {
                raw.dataset.theme = theme;
                for (const button of buttons)
                    button.setAttribute('aria-pressed', String(button.dataset.schemaTheme === theme));
            }
            for (const button of buttons)
                button.addEventListener('click', () => {
                    setTheme(button.dataset.schemaTheme);
                });
            setTheme('dark');
            controls.hidden = false;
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
        if (!copy || !status) return;
        copy.disabled = false;
        copy.addEventListener('click', async event => {
            event.stopPropagation();
            try {
                await navigator.clipboard.writeText(source);
                status.textContent = 'Copied!';
            } catch {
                status.textContent = 'Copy failed. Select the JSON to copy manually.';
            }
        });
    };
    document.addEventListener('input', event => {
        const input = event.target;
        if (!input.matches('[data-discovery-filter]')) return;
        const form = input.closest('form');
        const query = input.value.trim().toLowerCase().replace(/_/g, ' ');
        let matches = 0;
        form.querySelectorAll('.tool-discovery-option').forEach(card => {
            const name = card.querySelector('input[name="selected"]').value.toLowerCase().replace(/_/g, ' ');
            card.hidden = !name.includes(query);
            if (!card.hidden) matches++;
        });
        form.querySelector('[data-discovery-empty]').hidden = matches !== 0;
    });
    document.addEventListener('keydown', event => {
        if (event.key === 'Enter' && event.target.matches('[data-discovery-filter]')) event.preventDefault();
    });
    document.querySelectorAll('[data-schema-json]').forEach(initialize);
    document.addEventListener('toggle', event => {
        if (event.target.matches?.('.tool-discovery-schema[open]'))
            event.target.querySelectorAll('[data-schema-json]').forEach(initialize);
    }, true);
})();
