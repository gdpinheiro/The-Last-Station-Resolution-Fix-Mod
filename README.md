# The Last Gas Station - Aspect Fix Mod (starter)

This is a starter mod project for **The Last Gas Station** based on the game files you provided.
The file tree shows the game is a **Unity IL2CPP** build because it includes `GameAssembly.dll`, `UnityPlayer.dll`, and `TheLastGasStation_Data/il2cpp_data/Metadata/global-metadata.dat`. [file:55]
For IL2CPP Unity games, BepInEx documentation says you should use a **BepInEx 6 Bleeding Edge IL2CPP x64** build, extracted into the game root, then run the game once to generate the config and interop files. [web:65][web:56]

## What this mod does

This package gives you a **full source starter plugin** that targets the most likely fix path:
- watch the current game resolution,
- find the main camera,
- force its aspect to match `Screen.width / Screen.height`,
- disable Unity's built-in aspect lock when possible.

This is the correct first modding route when the issue is **internal rendering** instead of OS/window scaling. [web:65]

## Important limitation

I cannot truthfully guarantee this exact plugin will fix the game without the real game binaries and runtime logs in the sandbox.
Because the game is IL2CPP, camera/UI code may be customized, and some titles letterbox through custom scripts rather than the base Camera settings. [file:55][web:65]
So I built you a **real starter mod project** you can compile and iterate, instead of pretending I fully patched the game blind.

## Install framework

1. Download **BepInEx Unity IL2CPP win-x64** bleeding edge and extract it into the game folder. [web:65][web:56]
2. Run the game once; BepInEx docs say the first run on IL2CPP can take longer because it generates modding files. [web:65]
3. Build the plugin from this source and place the resulting DLL in `BepInEx/plugins/`.