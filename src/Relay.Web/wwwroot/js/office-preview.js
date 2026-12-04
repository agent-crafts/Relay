(() => {
    const dialog = document.getElementById('office-person-dialog');
    if (!dialog) return;
    let opener;
    document.querySelectorAll('[data-office-person]').forEach(button => {
        button.addEventListener('click', () => {
            opener = button;
            for (const field of ['name', 'role', 'department', 'status', 'task']) {
                document.getElementById('office-person-' + field).textContent = button.dataset[field];
            }
            dialog.showModal();
        });
    });
    dialog.addEventListener('close', () => opener?.focus());
})();

(() => {
    const panel=document.getElementById('office-activity');
    const toggle=document.getElementById('office-activity-toggle');
    const close=document.getElementById('office-activity-close');
    if(!panel||!toggle||!close)return;
    function setOpen(open){panel.hidden=!open;toggle.setAttribute('aria-expanded',String(open));if(open)close.focus();else toggle.focus();}
    toggle.addEventListener('click',()=>setOpen(panel.hidden));
    close.addEventListener('click',()=>setOpen(false));
    panel.addEventListener('keydown',e=>{if(e.key==='Escape')setOpen(false);});
})();
