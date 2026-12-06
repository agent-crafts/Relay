// Model output is data, never executable JavaScript.
const cdn = 'https://cdn.jsdelivr.net/npm/';
const modules = new Map();
function load(path) {
    if (!modules.has(path)) modules.set(path, import(cdn + path));
    return modules.get(path);
}
function style(path) {
    if (document.querySelector('link[href="' + cdn + path + '"]')) return;
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = cdn + path;
    document.head.append(link);
}
let sequence = 0;
function element(tag, text) {
    const node = document.createElement(tag);
    if (text !== undefined) node.textContent = text;
    return node;
}
function makeImageExpandable(img) {
    const trigger = element('button');
    trigger.type = 'button';
    trigger.className = 'playground-image-trigger';
    trigger.setAttribute('aria-label', 'Maximize diagram');
    trigger.setAttribute('aria-haspopup', 'dialog');
    trigger.title = 'Maximize diagram';

    const hint = element('span', '⛶');
    hint.className = 'playground-image-expand';
    hint.setAttribute('aria-hidden', 'true');
    trigger.append(img, hint);

    trigger.addEventListener('click', () => {
        const playground = trigger.closest('dialog');
        if (!playground?.open) return;

        const viewer = element('dialog');
        viewer.className = 'playground-image-viewer';
        viewer.setAttribute('aria-label', 'Expanded diagram');

        const toolbar = element('div');
        toolbar.className = 'playground-image-toolbar';
        const close = element('button', '↙ Minimize');
        close.type = 'button';
        close.className = 'btn';
        close.setAttribute('aria-label', 'Minimize diagram');
        toolbar.append(close);

        const preview = img.cloneNode();
        preview.removeAttribute('style');
        const viewport = element('div');
        viewport.className = 'playground-image-viewport';
        viewport.append(preview);
        viewer.append(toolbar, viewport);
        playground.append(viewer);

        close.addEventListener('click', () => viewer.close());
        preview.addEventListener('click', () => viewer.close());
        viewer.addEventListener('close', () => {
            viewer.remove();
            if (trigger.isConnected && playground.open) trigger.focus({ preventScroll: true });
        }, { once: true });

        viewer.showModal();
        close.focus();
    });

    return trigger;
}

function parseChart(source) {
    const data = JSON.parse(source);
    if (!['bar', 'line'].includes(data.type) || !Array.isArray(data.labels) || !Array.isArray(data.values)
        || data.labels.length < 1 || data.labels.length > 50 || data.labels.length !== data.values.length
        || !data.labels.every(x => typeof x === 'string' && x.length <= 100)
        || !data.values.every(Number.isFinite)) throw new Error('Invalid chart');
    return data;
}
async function renderBlock(code) {
    const language = [...code.classList].find(x => x.startsWith('language-'))?.slice(9);
    const source = code.textContent;
    const pre = code.parentElement;
    if (!language || source.length > 20000) return;
    const panel = element('div');
    panel.className = 'playground-rich';
    if (language === 'mermaid') {
        // Allow ordinary comments and reverse arrows; reject configuration and active content.
        if (/%%\s*\{|^\s*---|^\s*click\s|<\/?[a-z][^>]*>|\bimage\s*:/im.test(source))
            throw new Error('Unsupported diagram directive');
        const diagram = source.replace(/^[ \t]*%%(?!\s*\{).*$/gm, '')
            .replace(/\[([^\[\]\n"]*\([^\[\]\n"]*\)[^\[\]\n"]*)\]/g, '["$1"]');
        const { default: mermaid } = await load('mermaid@11.12.2/dist/mermaid.esm.min.mjs');
        mermaid.initialize({ startOnLoad: false, securityLevel: 'strict', maxTextSize: 20000, maxEdges: 100, flowchart: { htmlLabels: false }, suppressErrorRendering: true });
        const { svg } = await mermaid.render('relay-diagram-' + (++sequence), diagram);
        // SVG is displayed as an image, not injected as active DOM.
        const img = element('img');
        img.alt = 'Agent-generated diagram';
        img.style.maxWidth = '100%';
        img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(svg);
        panel.append(makeImageExpandable(img));
    } else if (language === 'math') {
        const { default: katex } = await load('katex@0.16.27/dist/katex.mjs');
        style('katex@0.16.27/dist/katex.min.css');
        katex.render(source, panel, { displayMode: true, trust: false, maxExpand: 100, maxSize: 10 });
    } else if (language === 'chart') {
        const data = parseChart(source);
        const { default: Chart } = await load('chart.js@4.5.1/auto/+esm');
        const canvas = element('canvas');
        canvas.setAttribute('role', 'img');
        canvas.setAttribute('aria-label', data.labels.map((x,i) => x + ': ' + data.values[i]).join(', '));
        panel.append(canvas);
        if (!pre.isConnected) return;
        pre.replaceWith(panel);
        new Chart(canvas, { type: data.type, data: { labels: data.labels, datasets: [{ label: 'Value', data: data.values, backgroundColor: '#819b85', borderColor: '#315c40' }] }, options: { animation: false, responsive: true } });
        return;
    } else if (language === 'ui') {
        const data = JSON.parse(source);
        if (typeof data.title !== 'string' || data.title.length > 200 || !Array.isArray(data.fields) || data.fields.length > 20) throw new Error('Invalid UI');
        panel.append(element('h3', data.title));
        for (const field of data.fields) {
            if (typeof field.label !== 'string' || field.label.length > 200 || !['text','email','password','checkbox'].includes(field.type)) throw new Error('Invalid field');
            const label = element('label', field.label);
            const input = element('input');
            input.type = field.type;
            input.autocomplete = 'off';
            label.append(input);
            panel.append(label);
        }
        const note = element('p', 'Interactive preview only — no data is submitted.');
        note.className = 'playground-rich-note';
        panel.append(note);
    } else {
        const { default: hljs } = await load('highlight.js@11.11.1/+esm');
        style('highlight.js@11.11.1/styles/github.min.css');
        if (hljs.getLanguage(language)) hljs.highlightElement(code);
        return;
    }
    if (pre.isConnected) pre.replaceWith(panel);
}
window.RelayRichContent = {
    async render(root) {
        for (const code of root.querySelectorAll('pre > code')) {
            try { await renderBlock(code); }
            catch (error) {
                console.warn('Relay rich content rendering failed:', error);
                const note = element('p', 'Preview unavailable. Original source is shown.');
                note.className = 'playground-rich-note';
                if (code.parentElement?.isConnected) code.parentElement.after(note);
            }
        }
    }
};
