// Network-only worker: never persist authenticated content or API responses.
self.addEventListener('fetch', event => {
    if (event.request.mode !== 'navigate') return;
    event.respondWith(fetch(event.request).catch(() => new Response(
        'Relay HQ requires an internet connection. Reconnect and reload to continue.',
        { status: 503, headers: { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' } }
    )));
});
