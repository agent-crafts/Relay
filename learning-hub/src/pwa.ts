if (typeof window !== 'undefined' && window.isSecureContext && 'serviceWorker' in navigator) {
  const manifest = document.querySelector<HTMLLinkElement>('link[rel="manifest"]');
  if (manifest) void navigator.serviceWorker.register(new URL('sw.js', manifest.href)).catch(error => console.warn('Learning Hub PWA registration failed', error));
}
