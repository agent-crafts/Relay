(() => {
    for (const prefix of ['tool', 'user']) {
        const dialog = document.getElementById(prefix + '-permissions-dialog');
        const opener = document.querySelector('[data-' + prefix + '-permissions-open]');
        if (!dialog || !opener) continue;
        const form = dialog.querySelector('form');
        const input = dialog.querySelector('[data-agent-search-input]');
        const rows = [...dialog.querySelectorAll('[data-agent-search-row]')];
        const empty = dialog.querySelector('[data-agent-search-empty]');
        function filter() {
            if (!input) return;
            const query = input.value.trim().toLowerCase();
            for (const row of rows) row.hidden = !row.dataset.searchText.toLowerCase().includes(query);
            empty.hidden = rows.some(row => !row.hidden);
            dialog.querySelector('.project-member-list').scrollTop = 0;
        }
        function reset() {
            form.reset();
            if (input) { input.value = ''; filter(); }
        }
        if (input) {
            dialog.querySelector('[data-agent-search-button]').addEventListener('click', filter);
            input.addEventListener('keydown', event => {
                if (event.key === 'Enter') { event.preventDefault(); filter(); }
            });
            input.addEventListener('input', () => { if (!input.value.trim()) filter(); });
        }
        opener.addEventListener('click', () => { reset(); dialog.showModal(); });
        dialog.querySelector('[data-' + prefix + '-permissions-close]').addEventListener('click', () => dialog.close());
        dialog.addEventListener('close', () => { reset(); opener.focus(); });
    }
    for (const opener of document.querySelectorAll('[data-tool-manage-open]')) {
        const dialog = document.getElementById(opener.getAttribute('aria-controls'));
        const form = dialog.querySelector('form');
        const input = form.querySelector('[data-expected-name]');
        const reset = () => { form.reset(); input.setCustomValidity(''); };
        opener.addEventListener('click', () => { reset(); dialog.showModal(); });
        input.addEventListener('input', () => input.setCustomValidity(input.value && input.value !== input.dataset.expectedName ? 'The name must match the tool’s current name exactly.' : ''));
        dialog.querySelector('[data-tool-manage-close]').addEventListener('click', () => dialog.close());
        dialog.addEventListener('close', () => { reset(); opener.focus(); });
    }
})();
