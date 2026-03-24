window.rg15Auth = window.rg15Auth || {
    getApiKey: function (storageKey) {
        return window.sessionStorage.getItem(storageKey);
    },
    setApiKey: function (storageKey, apiKey) {
        window.sessionStorage.setItem(storageKey, apiKey);
    },
    removeApiKey: function (storageKey) {
        window.sessionStorage.removeItem(storageKey);
    }
};
