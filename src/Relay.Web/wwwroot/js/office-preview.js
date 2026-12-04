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
