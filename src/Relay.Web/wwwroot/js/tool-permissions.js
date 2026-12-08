(() => {
    const dialog = document.getElementById('tool-permissions-dialog');
    const opener = document.querySelector('[data-tool-permissions-open]');
    if (!dialog || !opener) return;
    const form = dialog.querySelector('form');
    opener.addEventListener('click', () => {
        form.reset();
        dialog.showModal();
    });
    dialog.querySelector('[data-tool-permissions-close]').addEventListener('click', () => dialog.close());
    dialog.addEventListener('close', () => {
        form.reset();
        opener.focus();
    });
})();
