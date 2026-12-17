(() => {
    const discoveryDialog = document.querySelector('[data-mcp-discovery-dialog]');
    if (discoveryDialog) {
        const selection = discoveryDialog.querySelector('[data-mcp-discovery-selection]');
        const boxes = [...selection.querySelectorAll('input[name="selected"]:not(:disabled)')];
        const submit = selection.querySelector('button[type="submit"]');
        const all = selection.querySelector('[data-discovery-all]');
        const counter = selection.querySelector('[data-selection-count]');
        const update = () => {
            const count = boxes.filter(box => box.checked).length;
            submit.disabled = count === 0 || count > 100;
            all.disabled = boxes.length === 0;
            all.checked = boxes.length > 0 && count === boxes.length;
            all.indeterminate = count > 0 && count < boxes.length;
            counter.textContent = count + ' of ' + boxes.length + ' available tools selected';
        };
        all.addEventListener('change', () => {
            boxes.forEach(box => { box.checked = all.checked; });
            update();
        });
        boxes.forEach(box => box.addEventListener('change', update));
        update();
        const close = () => {
            if (selection.getAttribute('aria-busy') === 'true') return;
            discoveryDialog.close();
            discoveryDialog.remove();
            document.querySelector('[data-mcp-discover-trigger] button[type="submit"]')?.focus();
        };
        discoveryDialog.querySelector('[data-mcp-discovery-close]').addEventListener('click', close);
        discoveryDialog.addEventListener('cancel', event => {
            event.preventDefault();
            close();
        });
        discoveryDialog.showModal();
    }
    document.querySelectorAll('[data-mcp-dialog-open]').forEach(button => {
        const dialog = document.getElementById(button.getAttribute('aria-controls'));
        button.addEventListener('click', () => dialog?.showModal());
        dialog?.querySelector('[data-mcp-dialog-close]')?.addEventListener('click', () => dialog.close());
    });
    const editDialog = document.querySelector('#mcp-edit-dialog[data-mcp-edit-error="true"]');
    editDialog?.showModal();
    const credentialDialog = document.querySelector('#mcp-save-credential-dialog');
    credentialDialog?.addEventListener('close', () => credentialDialog.querySelector('form')?.reset());
    const manageDialog = document.querySelector('#mcp-manage-dialog');
    document.querySelector('[data-mcp-manage-open]')?.addEventListener('click', () => manageDialog?.showModal());
    manageDialog?.querySelector('[data-mcp-manage-close]')?.addEventListener('click', () => manageDialog.close());
    const filter = document.querySelector('[data-mcp-filter-form]');
    filter?.querySelector('[data-mcp-status-filter]')?.addEventListener('change', () => filter.requestSubmit());
    const form = document.querySelector('[data-mcp-import]');
    if (form) {
        const boxes = [...form.querySelectorAll('input[name="selected"]')];
        const all = form.querySelector('[data-mcp-all]');
        const count = form.querySelector('[data-mcp-count]');
        const button = form.querySelector('[data-mcp-import-button]');
        const update = () => {
            const selected = boxes.filter(box => box.checked).length;
            count.textContent = selected + ' selected';
            all.checked = selected === boxes.length;
            all.indeterminate = selected > 0 && selected < boxes.length;
            button.disabled = selected === 0 || selected > 100;
        };
        all.addEventListener('change', () => { boxes.forEach(box => { box.checked = all.checked; }); update(); });
        boxes.forEach(box => box.addEventListener('change', update));
        update();
    }
    document.querySelectorAll('[data-mcp-submit]').forEach(form => {
        form.addEventListener('submit', () => {
            const button = form.querySelector('button[type="submit"]');
            button.disabled = true;
            button.textContent = 'Working…';
            form.setAttribute('aria-busy', 'true');
        });
    });
})();
