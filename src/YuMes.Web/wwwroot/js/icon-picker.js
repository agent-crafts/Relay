'use strict';
(() => {
    const selector = '[data-icon-picker]';

    document.addEventListener('change', event => {
        const input = event.target;
        if (!(input instanceof Element) || !input.matches(selector + ' input[type="radio"]')) return;
        const picker = input.closest(selector);
        const preview = picker.querySelector('[data-icon-picker-preview]');
        const tile = input.nextElementSibling;
        const trigger = picker.querySelector('summary');
        preview.replaceChildren(...Array.from(tile.children, child => child.cloneNode(true)));
        const label = trigger.dataset.iconPickerLabel + ': ' + input.getAttribute('aria-label');
        trigger.setAttribute('aria-label', label);
        trigger.title = label;
        picker.open = false;
        trigger.focus();
    });

    document.addEventListener('invalid', event => {
        if (!(event.target instanceof Element)) return;
        const picker = event.target.closest(selector);
        if (picker) picker.open = true;
    }, true);

    document.addEventListener('click', event => {
        document.querySelectorAll(selector + '[open]').forEach(picker => {
            if (!picker.contains(event.target)) picker.open = false;
        });
    });

    document.addEventListener('keydown', event => {
        if (event.key !== 'Escape' || !(event.target instanceof Element)) return;
        const picker = event.target.closest(selector + '[open]');
        if (!picker) return;
        event.preventDefault();
        picker.open = false;
        picker.querySelector('summary').focus();
    });
})();
