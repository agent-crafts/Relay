(() => {
    const form = document.querySelector('[data-tool-filter-form]');
    if (!form) return;
    const type = form.querySelector('[data-tool-type-filter]');
    const server = form.querySelector('[data-tool-server-filter]');
    type.addEventListener('change', () => {
        if (server) server.disabled = true;
        form.requestSubmit();
    });
    server?.addEventListener('change', () => form.requestSubmit());
})();
