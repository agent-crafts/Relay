'use strict';

document.querySelectorAll('[data-project-dialog]').forEach(button => {
    button.addEventListener('click', () => {
        document.getElementById(button.dataset.projectDialog)?.showModal();
    });
});

document.querySelectorAll('[data-close-project-dialog]').forEach(button => {
    button.addEventListener('click', () => button.closest('dialog')?.close());
});

document.querySelector('dialog[data-open-on-load="true"]')?.showModal();

const assignDialog = document.getElementById('project-assign');
const searchForm = assignDialog?.querySelector('.project-member-search');
if (searchForm) {
    const button = searchForm.querySelector('[data-member-search-button]');
    const icon = button.querySelector('[data-member-search-icon]');
    const spinner = document.createElement('span');
    spinner.className = 'save-spinner';
    spinner.setAttribute('aria-hidden', 'true');
    spinner.hidden = true;
    button.append(spinner);
    const results = assignDialog.querySelector('[data-member-search-results]');
    const error = assignDialog.querySelector('[data-member-search-error]');

    async function search(url) {
        if (button.disabled) return;
        button.disabled = true;
        button.setAttribute('aria-label', 'Searching');
        icon.style.display = 'none';
        spinner.hidden = false;
        results.setAttribute('aria-busy', 'true');
        error.hidden = true;
        try {
            const response = await fetch(url, { headers: { Accept: 'text/html' } });
            if (!response.ok || response.redirected) throw new Error('Search failed');
            const page = new DOMParser().parseFromString(await response.text(), 'text/html');
            const incoming = page.querySelector('[data-member-search-results]');
            if (!incoming) throw new Error('Search results unavailable');
            results.replaceChildren(...incoming.childNodes);
        } catch {
            error.textContent = 'Could not search accounts. Please try again.';
            error.hidden = false;
        } finally {
            button.disabled = false;
            button.setAttribute('aria-label', 'Search');
            icon.style.display = '';
            spinner.hidden = true;
            results.removeAttribute('aria-busy');
        }
    }

    searchForm.addEventListener('submit', event => {
        event.preventDefault();
        const url = new URL(searchForm.action, location.href);
        url.search = new URLSearchParams(new FormData(searchForm)).toString();
        search(url);
    });

    results.addEventListener('click', event => {
        const link = event.target.closest('.project-member-pagination a');
        if (!link || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        search(link.href);
    });
}
