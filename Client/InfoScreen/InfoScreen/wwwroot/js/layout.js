window.layoutInterop = {
    isPortrait: function () {
        return window.innerWidth <= window.innerHeight;
    },

    listenForOrientationChange: function (dotNetRef) {
        let mql = window.matchMedia("(max-aspect-ratio: 1/1)");

        function handler(e) {
            dotNetRef.invokeMethodAsync("OnOrientationChanged", e.matches);
        }

        if (mql.addEventListener) {
            mql.addEventListener("change", handler);
        } else {
            mql.addListener(handler);
        }
    }
};
