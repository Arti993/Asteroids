mergeInto(LibraryManager.library, {
    LogFirebaseEvent: function (eventNamePtr) {
        var eventName = UTF8ToString(eventNamePtr);

        if (typeof window.logFirebaseEvent === "function") {
            window.logFirebaseEvent(eventName);
            return;
        }

        if (typeof window.gtag === "function") {
            window.gtag("event", eventName);
        }
    }
});
