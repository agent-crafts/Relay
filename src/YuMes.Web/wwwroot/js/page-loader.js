'use strict';
(() => {
    const root = document.documentElement;
    let recovery;
    const hide = () => {
        clearTimeout(recovery);
        root.classList.remove('relay-loading');
    };
    const show = () => {
        root.classList.add('relay-loading');
        clearTimeout(recovery);
        // Recover if navigation is canceled or the server returns a download.
        recovery = setTimeout(hide, 30000);
    };
    show();
    // Keep the outgoing overlay visible until the browser replaces the document.
    // Reveal the incoming document after its load event and a rendering opportunity.
    const ready = () => requestAnimationFrame(() => requestAnimationFrame(hide));
    window.addEventListener('load', ready, { once:true });
    window.addEventListener('pageshow', event => { if (event.persisted) hide(); });
    window.addEventListener('click', event => {
        if (event.defaultPrevented || event.button !== 0 || event.ctrlKey ||
            event.metaKey || event.shiftKey || event.altKey) return;
        const link = event.target instanceof Element ? event.target.closest('a[href]') : null;
        if (!link || link.hasAttribute('download') ||
            (link.target && link.target.toLowerCase() !== '_self') ||
            link.getAttribute('aria-disabled') === 'true') return;
        const url = new URL(link.href, location.href);
        if (!['http:', 'https:'].includes(url.protocol) || url.origin !== location.origin) return;
        if (url.pathname === location.pathname && url.search === location.search && url.hash) return;
        show();
    });
})();
