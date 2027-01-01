import { dotnet } from './_framework/dotnet.js'

if (typeof window === "undefined") throw new Error("Expected to be running in a browser");

globalThis.minesweeperBrowser = {
    getItem: key => globalThis.localStorage.getItem(key),
    setItem: (key, value) => globalThis.localStorage.setItem(key, value),
    removeItem: key => globalThis.localStorage.removeItem(key),
    openUri: uri => globalThis.open(uri, "_blank", "noopener,noreferrer"),
    reload: () => globalThis.location.reload(),
    playSound: (base64, contentType) => {
        const audio = new Audio(`data:${contentType};base64,${base64}`);
        const playback = audio.play();
        if (playback) playback.catch(error => console.error("Could not play game audio.", error));
    },
    vibrate: milliseconds => globalThis.navigator.vibrate?.(milliseconds)
};

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .create();

const config = dotnetRuntime.getConfig();
await dotnetRuntime.runMain(config.mainAssemblyName, [globalThis.location.href]);
