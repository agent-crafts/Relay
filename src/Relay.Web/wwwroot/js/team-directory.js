(() => {
    const page = document.querySelector('.td-page');
    if (!page) return;
    const canvas = page.querySelector('.td-canvas');
    const tree = page.querySelector('.td-tree');
    const output = page.querySelector('.td-zoom');
    const branches = [...page.querySelectorAll('.td-department')];
    let zoom = 0.8;
    function setExpanded(button, expanded) {
        button.setAttribute('aria-expanded', String(expanded));
        document.getElementById(button.getAttribute('aria-controls')).hidden = !expanded;
    }
    function setZoom(value) {
        zoom = Math.min(1.5, Math.max(0.35, value));
        tree.style.zoom = String(zoom);
        output.textContent = Math.round(zoom * 100) + '%';
    }
    branches.forEach(button => button.addEventListener('click', () => {
        setExpanded(button, button.getAttribute('aria-expanded') !== 'true');
    }));
    page.querySelectorAll('[data-td-action]').forEach(button => button.addEventListener('click', () => {
        switch (button.dataset.tdAction) {
            case 'expand': branches.forEach(branch => setExpanded(branch, true)); break;
            case 'collapse': branches.forEach(branch => setExpanded(branch, false)); break;
            case 'in': setZoom(zoom + 0.1); break;
            case 'out': setZoom(zoom - 0.1); break;
            case 'fit':
                setZoom(1);
                setZoom(Math.min(1, canvas.clientWidth / tree.scrollWidth));
                canvas.scrollLeft = 0;
                canvas.scrollTop = 0;
                break;
        }
    }));
})();
