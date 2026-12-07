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
