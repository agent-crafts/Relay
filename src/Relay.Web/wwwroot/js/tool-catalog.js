(() => {
    const filter = document.querySelector('[data-tool-type-filter]');
    if (!filter) return;
    const server = document.querySelector('[data-tool-server-filter]');
    const cards = [...document.querySelectorAll('[data-tool-type]')];
    const count = document.querySelector('[data-tool-roster-count]');
    const empty = document.querySelector('[data-tool-filter-empty]');
    const update = () => {
        const isMcp = filter.value === 'Mcp';
        server.hidden = !isMcp;
        server.style.display = isMcp ? '' : 'none';
        if (!isMcp) server.value = '';
        let visible = 0;
        for (const card of cards) {
            const matches = card.dataset.toolType === filter.value && (!isMcp || !server.value || card.dataset.toolServer === server.value);
            card.hidden = !matches;
            card.style.display = matches ? '' : 'none';
            if (matches) visible++;
        }
        count.textContent = visible + ' registered';
        empty.hidden = visible !== 0;
        empty.style.display = visible === 0 ? '' : 'none';
    };
    filter.addEventListener('change', update);
    server.addEventListener('change', update);
    filter.hidden = false;
    update();
})();
