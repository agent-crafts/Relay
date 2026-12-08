'use strict';
const menu = document.getElementById('menu');
const sidebar = document.getElementById('sidebar');
const sidebarClose = document.getElementById('sidebar-close');
const shell = document.querySelector('.shell');
const mobile = window.matchMedia('(max-width: 720px)');
function setNavigation(open) {
    document.body.classList.toggle('open', open);
    menu.setAttribute('aria-expanded', String(open));
    sidebar.inert = mobile.matches && !open;
    shell.inert = mobile.matches && open;
    if (mobile.matches && open) sidebarClose.focus();
}
menu.addEventListener('click', () => setNavigation(menu.getAttribute('aria-expanded') !== 'true'));
sidebarClose.addEventListener('click', () => { setNavigation(false); menu.focus(); });
sidebar.addEventListener('click', event => { if (event.target.closest('a')) setNavigation(false); });
document.addEventListener('keydown', event => {
    if (event.key === 'Escape' && !document.querySelector('dialog[open]') && document.body.classList.contains('open')) {
        setNavigation(false);
        menu.focus();
    }
});
mobile.addEventListener('change', () => setNavigation(false));
setNavigation(false);

// Compensate for scrollbar space only when navigation overflows vertically.
const sidebarNavigation = sidebar.querySelector('.sidebar-navigation');
if (sidebarNavigation) {
    const updateSidebarOverflow = () => {
        sidebarNavigation.classList.toggle(
            'is-scrollable',
            sidebarNavigation.scrollHeight > sidebarNavigation.clientHeight + 1
        );
    };

    const sidebarResizeObserver = new ResizeObserver(updateSidebarOverflow);
    sidebarResizeObserver.observe(sidebarNavigation);
    for (const child of sidebarNavigation.children) {
        sidebarResizeObserver.observe(child);
    }
    updateSidebarOverflow();
}

const signoutDialog = document.getElementById('signout-dialog');
document.getElementById('open-signout')?.addEventListener('click', () => signoutDialog.showModal());

document.querySelectorAll('.user-avatar img').forEach(image => {
    image.addEventListener('error', () => image.remove(), { once: true });
    if (image.complete && !image.naturalWidth) image.remove();
});

const savingButtons = new WeakMap();
function setSaving(form, button, saving) {
    if (saving) savingButtons.set(button, button.getAttribute('aria-label'));
    button.disabled = saving;
    if (saving) {
        form.setAttribute('aria-busy', 'true');
        button.setAttribute('aria-label', 'Saving changes');
    } else {
        form.removeAttribute('aria-busy');
        const label = savingButtons.get(button);
        if (label === null) button.removeAttribute('aria-label');
        else button.setAttribute('aria-label', label);
        savingButtons.delete(button);
    }
    button.querySelector('[data-save-icon]').toggleAttribute('hidden', saving);
    button.querySelector('.save-spinner').hidden = !saving;
}

const saveFormSelector = '[data-access-save], [data-agent-save]';
document.addEventListener('submit', event => {
    const form = event.target;
    if (event.defaultPrevented || !form.matches(saveFormSelector)) return;
    const button = form.querySelector('button[type="submit"]');
    if (button.disabled) { event.preventDefault(); return; }
    setSaving(form, button, true);
});
window.addEventListener('pageshow', () => {
    document.querySelectorAll(saveFormSelector).forEach(form => {
        const button = form.querySelector('button[type="submit"]');
        if (savingButtons.has(button)) setSaving(form, button, false);
    });
});

document.querySelectorAll('[data-toast], [data-access-toast], [data-agent-toast]').forEach(toast => {
    toast.querySelector('[data-dismiss-toast]').addEventListener('click', () => toast.remove());
    if (!toast.classList.contains('toast-error')) window.setTimeout(() => {
        if (!toast.contains(document.activeElement)) toast.remove();
    }, 5000);
});

const projectSelector = document.getElementById('sidebar-project');
projectSelector?.addEventListener('change', () => {
    if (projectSelector.value) projectSelector.form.requestSubmit();
});
