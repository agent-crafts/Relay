(() => {
    const dialog = document.getElementById('agent-playground-dialog');
    const opener = document.getElementById('open-playground');
    if (!dialog || !opener) return;

    const form = document.getElementById('playground-form');
    let current = null;
    opener.addEventListener('click', () => dialog.showModal());
    dialog.querySelector('[data-playground-close]').addEventListener('click', () => dialog.close());
    dialog.addEventListener('close', () => { current?.abort(); opener.focus(); });
    if (new URLSearchParams(window.location.search).get('playground') === 'true') {
        dialog.showModal();
        const url = new URL(window.location.href);
        url.searchParams.delete('playground');
        window.history.replaceState(window.history.state, '', url);
    }
    if (!form) return;

    const messages = document.getElementById('playground-messages');
    const status = document.getElementById('playground-status');
    const prompt = document.getElementById('playground-prompt');
    const send = form.querySelector('[type=submit]');
    const stop = form.querySelector('[data-playground-cancel]');
    const reset = dialog.querySelector('[data-playground-new]');
    const history = [];
    let conversationVersion = null;

    function append(role, value) {
        const bubble = document.createElement('div');
        bubble.className = 'studio-playground-message studio-playground-' + role;
        const label = document.createElement('strong');
        label.textContent = role === 'user' ? 'You' : 'Agent';
        const body = document.createElement('div');
        body.textContent = value;
        bubble.append(label, body);
        messages.append(bubble);
        messages.scrollTop = messages.scrollHeight;
        return bubble;
    }

    reset.addEventListener('click', () => {
        if (current) return;
        history.length = 0;
        conversationVersion = null;
        messages.replaceChildren();
        prompt.value = '';
        status.textContent = 'New chat';
        prompt.focus();
    });
    stop.addEventListener('click', () => current?.abort());
    prompt.addEventListener('keydown', event => {
        if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) {
            event.preventDefault();
            if (!current) form.requestSubmit();
        }
    });

    form.addEventListener('submit', async event => {
        event.preventDefault();
        if (current || !prompt.value.trim()) return;
        if (history.length >= 20) {
            status.textContent = 'Conversation limit reached. Start a new chat.';
            return;
        }

        const input = prompt.value.trim();
        const data = new FormData(form);
        data.set('prompt', input);
        if (conversationVersion) data.set('conversationVersion', conversationVersion);
        history.forEach((turn, i) => {
            data.set('history[' + i + '].User', turn.user);
            data.set('history[' + i + '].Assistant', turn.assistant);
        });

        const controller = new AbortController();
        current = controller;
        send.disabled = reset.disabled = true;
        stop.disabled = false;
        prompt.value = '';
        const userBubble = append('user', input);
        status.textContent = 'Agent is responding…';

        try {
            const response = await fetch(form.action, {
                method: 'POST', body: data, signal: controller.signal,
                headers: { Accept: 'application/json' }, credentials: 'same-origin'
            });
            const result = await response.json().catch(() => ({}));
            if (!response.ok || typeof result.output !== 'string' || !result.activeVersionId)
                throw new Error(result.error || 'Execution failed. Reload or sign in again if needed.');

            history.push({ user: input, assistant: result.output });
            conversationVersion = result.activeVersionId;
            const bubble = append('assistant', result.output);
            const copy = document.createElement('button');
            copy.type = 'button';
            copy.className = 'btn';
            copy.textContent = 'Copy';
            copy.addEventListener('click', async () => {
                try { await navigator.clipboard.writeText(result.output); }
                catch { status.textContent = 'Unable to copy response.'; }
            });
            bubble.append(copy);
            status.textContent = 'Ready';
        } catch (error) {
            userBubble.remove();
            if (!prompt.value) prompt.value = input;
            status.textContent = controller.signal.aborted ? 'Stopped' : error.message;
        } finally {
            current = null;
            send.disabled = reset.disabled = false;
            stop.disabled = true;
            if (dialog.open) prompt.focus();
        }
    });
})();
