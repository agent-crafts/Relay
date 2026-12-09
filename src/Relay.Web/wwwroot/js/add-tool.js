(() => {
    const dialog = document.querySelector('#add-tool-dialog');
    const trigger = document.querySelector('[data-add-tool]');
    if (!dialog || !trigger) return;
    const type = dialog.querySelector('[data-add-tool-type]');
    const error = dialog.querySelector('[data-add-tool-error]');
    let busy = false;
    const swap = () => dialog.querySelectorAll('[data-add-tool-panel]').forEach(panel => {
        panel.hidden = panel.dataset.addToolPanel !== type.value;
        panel.style.display = panel.hidden ? 'none' : '';
    });
    trigger.addEventListener('click', () => { swap(); dialog.showModal(); });
    type.addEventListener('change', swap);
    dialog.querySelector('[data-close-add-tool]').addEventListener('click', () => { if (!busy) dialog.close(); });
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
            dialog.querySelector('[data-add-tool-panel="Mcp"]').innerHTML = await response.text();
        } catch {
            error.textContent = 'Request failed. Check the connection and try again.';
            error.hidden = false;
        } finally {
            busy = false;
            type.disabled = false;
            button.disabled = false;
            form.removeAttribute('aria-busy');
        }
    });
})();
