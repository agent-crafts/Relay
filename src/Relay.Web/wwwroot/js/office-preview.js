(() => {
    const dialog = document.getElementById('office-person-dialog');
    if (!dialog) return;
    let opener;
    document.querySelectorAll('[data-office-person]').forEach(button => {
        button.addEventListener('click', () => {
            opener = button;
            for (const field of ['name', 'role', 'department', 'status', 'task']) {
                document.getElementById('office-person-' + field).textContent = button.dataset[field];
            }
            dialog.showModal();
        });
    });
    dialog.addEventListener('close', () => opener?.focus());
})();
