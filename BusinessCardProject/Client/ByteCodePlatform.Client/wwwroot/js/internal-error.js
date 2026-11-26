// Recovery is explicit: automatic reloads can discard form input or loop offline.
document.addEventListener('DOMContentLoaded', () => {
    document.querySelector('#blazor-error-ui .reload')?.addEventListener('click', event => {
        event.preventDefault();
        window.location.reload();
    });
});
