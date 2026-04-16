/**
 * Layout orientation detection for MainLayout.
 *
 * Blazor Server renders HTML on the server, so it has no idea what size the
 * browser window is.  CSS media queries handle this automatically for styling,
 * but when we need *different HTML* (sidebar vs topbar), we must tell the
 * server.  This tiny script bridges that gap.
 */
window.layoutInterop = {

    /** Returns true when the viewport is taller than it is wide (portrait). */
    isPortrait: function () {
        return window.innerWidth <= window.innerHeight;
    },

    /**
     * Starts listening for viewport changes and calls the .NET method
     * OnOrientationChanged(bool isPortrait) whenever the aspect ratio
     * crosses the 1:1 threshold.
     *
     * dotNetRef  – a DotNetObjectReference passed from Blazor
     *
     * We use a matchMedia listener instead of a resize event because:
     *  1. It fires only when the threshold is actually crossed, not on
     *     every pixel of resize — much more efficient.
     *  2. It matches the exact same condition as our CSS media query
     *     (@media (max-aspect-ratio: 1/1)), keeping JS and CSS in sync.
     */
    listenForOrientationChange: function (dotNetRef) {
        var mql = window.matchMedia("(max-aspect-ratio: 1/1)");

        function handler(e) {
            dotNetRef.invokeMethodAsync("OnOrientationChanged", e.matches);
        }

        // Modern browsers use addEventListener; older ones use addListener.
        if (mql.addEventListener) {
            mql.addEventListener("change", handler);
        } else {
            mql.addListener(handler);
        }
    }
};
