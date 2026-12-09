(() => {
    const dialog = document.querySelector('#add-tool-dialog');
    const trigger = document.querySelector('[data-add-tool]');
    if (!dialog || !trigger) return;
    const type = dialog.querySelector('[data-add-tool-type]');
    const error = dialog.querySelector('[data-add-tool-error]');
    let busy = false;
    const fallback = dialog.querySelector('[data-add-tool-fallback]');
    const mcp = dialog.querySelector('[data-add-tool-panel="Mcp"]');
    const connection = mcp.innerHTML;
    const syncFooter = () => {
        const panel = [...dialog.querySelectorAll('[data-add-tool-panel]')].find(p => !p.hidden);
        fallback.hidden = !!panel?.querySelector('.studio-footer');
        fallback.style.display = fallback.hidden ? 'none' : '';
    };
    const swap = () => dialog.querySelectorAll('[data-add-tool-panel]').forEach(panel => {
        panel.hidden = panel.dataset.addToolPanel !== type.value;
        panel.style.display = panel.hidden ? 'none' : '';
    });
    trigger.addEventListener('click', () => { swap(); syncFooter(); dialog.showModal(); });
    type.addEventListener('change', async () => {
        swap();
        syncFooter();
        error.hidden = true;
        if (type.value !== 'Native') return;
        const panel = dialog.querySelector('[data-add-tool-panel="Native"]');
        panel.textContent = 'Loading native tools…';
        busy = true;
        type.disabled = true;
        try {
            const response = await fetch(panel.dataset.nativeUrl, { credentials: 'same-origin', cache: 'no-store' });
            if (!response.ok || response.redirected) throw new Error('Request failed');
            panel.innerHTML = await response.text();
        } catch {
            const message = document.createElement('p');
            message.className = 'studio-error-message';
            message.setAttribute('role', 'alert');
            message.textContent = 'Could not load native tools. Switch type and retry.';
            panel.replaceChildren(message);
        } finally {
            busy = false;
            type.disabled = false;
            syncFooter();
        }
    });
    dialog.addEventListener('change', event => {
        const input = event.target;
        if (!input.matches('input[data-discovery-all], input[name="selected"]')) return;
        const form = input.closest('form');
        const all = form?.querySelector('[data-discovery-all]');
        if (!all) return;
        const choices = [...form.querySelectorAll('input[name="selected"]')];
        if (input === all) choices.forEach(choice => { choice.checked = all.checked; });
        const count = choices.filter(choice => choice.checked).length;
        all.checked = count === choices.length && count > 0;
        all.indeterminate = count > 0 && count < choices.length;
    });
    dialog.addEventListener('click', event => {
        if (event.target.closest('[data-close-add-tool]') && !busy) dialog.close();
        if (event.target.closest('[data-mcp-back]') && !busy) {
            mcp.innerHTML = connection;
            syncFooter();
        }
    });
    dialog.addEventListener('cancel', event => { if (busy) event.preventDefault(); });
    dialog.addEventListener('close', () => trigger.focus());
    dialog.addEventListener('submit', async event => {
        const form = event.target;
        if (!form.matches('[data-add-tool-submit]')) return;
        event.preventDefault();
        if (busy) return;
        const data = new FormData(form);
        if (data.has('selected') || form.querySelector('[name="selected"]')) {
            const count = data.getAll('selected').length;
            if (!count || count > 100) { error.textContent = 'Select between 1 and 100 tools.'; error.hidden = false; return; }
        }
        busy = true;
        error.hidden = true;
        type.disabled = true;
        const button = form.querySelector('button[type="submit"]');
        button.disabled = true;
        form.setAttribute('aria-busy', 'true');
        try {
            const response = await fetch(form.action, { method: 'POST', body: data, credentials: 'same-origin' });
            if (!response.ok || response.redirected) throw new Error('Request failed');
            if (response.headers.get('content-type')?.includes('application/json')) {
                const result = await response.json();
                window.location.assign(result.redirect);
                return;
            }
            form.closest('[data-add-tool-panel]').innerHTML = await response.text();
        } catch {
            error.textContent = 'Request failed. Check whether the tools are already registered and try again.';
            error.hidden = false;
        } finally {
            busy = false;
            type.disabled = false;
            button.disabled = false;
            form.removeAttribute('aria-busy');
            syncFooter();
        }
    });
})();
