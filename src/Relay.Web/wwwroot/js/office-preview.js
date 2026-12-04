(() => {
    const personDialog=document.getElementById('office-person-dialog');
    const context=document.getElementById('office-context');
    const roster=[...document.querySelectorAll('[data-office-person]')];
    if(!personDialog||!context)return;
    let opener, contextOpener, switching=false;
    function showPerson(button,source){
        opener=source;
        for(const field of ['name','role','department','status','task'])document.getElementById('office-person-'+field).textContent=button.dataset[field];
        personDialog.showModal();
    }
    roster.forEach(button=>button.addEventListener('click',()=>showPerson(button,button.offsetParent?button:document.querySelector('[data-office-panel="team"]'))));
    personDialog.addEventListener('close',()=>opener?.focus());
    if(!roster.length){for(const type of ['team','work'])document.getElementById('office-'+type+'-list').textContent='No team members yet.';}
    for(const button of roster){
        for(const type of ['team','work']){
            const item=document.createElement('article');item.className='office-context-item';
            const action=document.createElement('button');action.type='button';action.className='btn';action.textContent=button.dataset.name+' · '+button.dataset.status;
            const detail=document.createElement('p');detail.textContent=type==='team'?button.dataset.role+' · '+button.dataset.department:button.dataset.task;
            action.addEventListener('click',()=>{switching=true;context.close();showPerson(button,contextOpener);});
            item.append(action,detail);document.getElementById('office-'+type+'-list').append(item);
        }
    }
    document.querySelectorAll('[data-office-panel]').forEach(button=>button.addEventListener('click',()=>{
        contextOpener=button;
        const type=button.dataset.officePanel;
        document.getElementById('office-context-title').textContent=type[0].toUpperCase()+type.slice(1);
        context.querySelectorAll('[data-context]').forEach(section=>section.hidden=section.dataset.context!==type);
        context.showModal();
    }));
    context.addEventListener('close',()=>{if(switching){switching=false;return;}contextOpener?.focus();});
})();

// Fullscreen the office panel, keeping its camera controls and header available.
(() => {
    const panel = document.getElementById('office-living-panel');
    const toggle = document.getElementById('office-fullscreen-toggle');
    const message = document.getElementById('office-fullscreen-message');
    if (!panel || !toggle || !document.fullscreenEnabled || !panel.requestFullscreen) return;
    toggle.hidden = false;
    const sync = () => {
        const active = document.fullscreenElement === panel;
        const label = active ? 'Exit fullscreen' : 'Enter fullscreen';
        toggle.setAttribute('aria-label', label);
        toggle.setAttribute('aria-pressed', String(active));
        toggle.title = label;
        toggle.querySelector('path').setAttribute('d', active ? 'M3 8h5V3 M21 8h-5V3 M16 21v-5h5 M8 21v-5H3' : 'M8 3H3v5 M16 3h5v5 M21 16v5h-5 M3 16v5h5');
    };
    document.addEventListener('fullscreenchange', sync);
    toggle.addEventListener('click', async () => {
        message.hidden = true;
        try {
            if (document.fullscreenElement === panel) await document.exitFullscreen();
            else await panel.requestFullscreen();
        } catch {
            message.textContent = 'Fullscreen is unavailable in this browser.';
            message.hidden = false;
        }
    });
})();
