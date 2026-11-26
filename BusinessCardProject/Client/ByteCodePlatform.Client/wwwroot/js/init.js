(function () {
    'use strict';
    try {
        const saved = localStorage.getItem('userSettings');
        const settings = saved ? JSON.parse(saved) : null;
        document.documentElement.dataset.theme = String(settings?.IsDark === true);
    } catch { document.documentElement.dataset.theme = 'false'; }
})();
