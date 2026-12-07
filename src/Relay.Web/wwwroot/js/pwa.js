if ('serviceWorker' in navigator && window.isSecureContext) {
    const script = document.currentScript;
    const workerUrl = new URL('../sw.js', script.src);
    navigator.serviceWorker.register(workerUrl).catch(error => {
        console.warn('Relay PWA registration failed.', error);
    });
}
