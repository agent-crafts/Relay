(() => {
    const dialog = document.getElementById('agent-playground-dialog');
    const opener = document.getElementById('open-playground');

    if (!dialog || !opener) return;

    const form = document.getElementById('playground-form');
    let current = null;

    opener.addEventListener('click', () => dialog.showModal());
    dialog.querySelector('[data-playground-close]').addEventListener('click', () => dialog.close());
    dialog.addEventListener('close', () => { current?.abort(); opener.focus(); });

    if (!form) return;

    const status = document.getElementById('playground-status');
    const output = document.getElementById('playground-output');
    const run = form.querySelector('[type=submit]');
    const cancel = form.querySelector('[data-playground-cancel]');

    cancel.addEventListener('click', () => current?.abort());

    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (current) return;

        const controller = new AbortController();
        current = controller;

        run.disabled = true;
        cancel.disabled = false;
        status.textContent = 'Running…';
        output.textContent = '';

        try {
            const response = await fetch(form.action, {
                method: 'POST', body: new FormData(form), signal: controller.signal,
                headers: { Accept: 'application/json' }, credentials: 'same-origin'
            });

            const data = await response.json().catch(() => ({}));
            if (!response.ok || typeof data.output !== 'string')
                throw new Error(data.error || 'Execution failed. Reload or sign in again if needed.');

            output.textContent = data.output;
            status.textContent = 'Completed';
        } catch (error) {
            status.textContent = controller.signal.aborted ? 'Cancelled' : 'Failed';
            output.textContent = controller.signal.aborted ? 'Run cancelled.' : error.message;
        } finally {
            current = null;
            run.disabled = false;
            cancel.disabled = true;
        }
    });
})();
