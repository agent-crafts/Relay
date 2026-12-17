'use strict';
(() => {
    const root = document.documentElement;
    const revealDelay = 150;
    let reveal;
    let recovery;
    const hide = () => {
        clearTimeout(reveal);
        clearTimeout(recovery);
        root.classList.remove('yumes-loading');
    };
    const show = () => {
        clearTimeout(reveal);
        clearTimeout(recovery);
        // Fast navigations should not flash the overlay.
        if (!root.classList.contains('yumes-loading')) {
            reveal = setTimeout(() => root.classList.add('yumes-loading'), revealDelay);
        }
        // Recover if navigation is canceled or the server returns a download.
        recovery = setTimeout(hide, 30000);
    };
    // A completed inline button action already showed its progress on the previous page.
    if (root.dataset.skipInitialLoader !== 'true') show();
    // Keep a shown overlay until the browser replaces the document.
    // Cancel a pending reveal as soon as the incoming document has loaded.
    const ready = () => {
        clearTimeout(reveal);
        requestAnimationFrame(() => requestAnimationFrame(hide));
    };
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
