'use strict';
(() => {
    const root = document.documentElement;
    const hide = () => root.classList.remove('relay-loading');
    root.classList.add('relay-loading');
    document.addEventListener('DOMContentLoaded', hide, { once:true });
    window.addEventListener('pageshow', hide);
    // pagehide avoids showing an overlay for canceled clicks, downloads or new tabs.
    window.addEventListener('pagehide', () => root.classList.add('relay-loading'));
})();
