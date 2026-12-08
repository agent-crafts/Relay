(() => {
    for (const prefix of ['tool', 'user']) {
        const dialog = document.getElementById(prefix + '-permissions-dialog');
        const opener = document.querySelector('[data-' + prefix + '-permissions-open]');
        if (!dialog || !opener) continue;
        const form = dialog.querySelector('form');
        opener.addEventListener('click', () => { form.reset(); dialog.showModal(); });
        dialog.querySelector('[data-' + prefix + '-permissions-close]').addEventListener('click', () => dialog.close());
        dialog.addEventListener('close', () => { form.reset(); opener.focus(); });
    }
})();
