(() => {
    const page = document.querySelector('.td-page');
    if (!page) return;
    const canvas = page.querySelector('.td-canvas');
    let tree = page.querySelector('[data-td-panel="organization"]');
    const output = page.querySelector('.td-zoom');
    const branches = [...page.querySelectorAll('[data-td-branch]')];
    const activeBranches = () => branches.filter(button => tree.contains(button));
    let zoom = 1;
    function setExpanded(button, expanded) {
        button.setAttribute('aria-expanded', String(expanded));
        document.getElementById(button.getAttribute('aria-controls')).hidden = !expanded;
    }
    function setZoom(value) {
        zoom = Math.min(1.5, Math.max(0.35, value));
        tree.style.zoom = String(zoom);
        output.textContent = Math.round(zoom * 100) + '%';
    }
    page.querySelectorAll('[data-td-view]').forEach(button => button.addEventListener('click', () => {
        const view = button.dataset.tdView;
        page.querySelectorAll('[data-td-view]').forEach(option => option.setAttribute('aria-pressed', String(option === button)));
        page.querySelectorAll('[data-td-panel]').forEach(panel => { panel.hidden = panel.dataset.tdPanel !== view; });
        tree = page.querySelector('[data-td-panel="' + view + '"]');
        page.querySelector('#td-chart-title').textContent = view === 'organization' ? 'Organization chart' : 'Departments';
        setZoom(1);
        canvas.scrollLeft = 0;
        canvas.scrollTop = 0;
    }));
    branches.forEach(button => button.addEventListener('click', () => {
        setExpanded(button, button.getAttribute('aria-expanded') !== 'true');
    }));
    page.querySelectorAll('[data-td-action]').forEach(button => button.addEventListener('click', () => {
        switch (button.dataset.tdAction) {
            case 'expand': activeBranches().forEach(branch => setExpanded(branch, true)); break;
            case 'collapse': activeBranches().forEach(branch => setExpanded(branch, false)); break;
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
