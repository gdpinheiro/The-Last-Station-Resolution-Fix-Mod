# Install

1. Confirm the game folder contains `TheLastGasStation.exe`, `GameAssembly.dll`, and `UnityPlayer.dll`. [file:55]
2. Install BepInEx 6 IL2CPP x64 bleeding edge into the game root. [web:65][web:56]
3. Run the game once to generate `BepInEx/config` and interop files. [web:65]
4. Build `TheLastGasStation.AspectFix.csproj`.
5. Copy the built DLL to `BepInEx/plugins/`.
6. Launch the game and inspect `BepInEx/LogOutput.txt`.