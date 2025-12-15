
window.bootstrapModal = {
    show: (id) => {
        const element = document.getElementById(id);
        if (!element) return;
        bootstrap.Modal.getOrCreateInstance(element).show();
    },
    hide: (id) => {
        const element = document.getElementById(id);
        if (!element) return;
        bootstrap.Modal.getOrCreateInstance(element).hide();
    }
};
