window.neravelSettings = {
    get: key => {
        try { return localStorage.getItem(key); } catch { return null; }
    },
    set: (key, value) => {
        try {
            if (value === null || value === undefined) { localStorage.removeItem(key); }
            else { localStorage.setItem(key, value); }
        } catch { /* storage unavailable: nothing to remember */ }
    },
    browserZone: () => {
        try { return Intl.DateTimeFormat().resolvedOptions().timeZone || null; } catch { return null; }
    }
};

window.neravelPage = {
    scrollToId: id => {
        const element = document.getElementById(id);
        if (element) { element.scrollIntoView(); }
    }
};
