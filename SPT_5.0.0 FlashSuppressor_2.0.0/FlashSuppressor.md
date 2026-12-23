# Flash Suppressor

A BepInEx IL2CPP plugin for SPT 5.0.0 that adjusts muzzle flash lighting and firing smoke.

## Build and install

Build `FlashSuppressor.csproj` with the .NET 10 SDK. The project targets .NET 10, uses `D:\Escape From Tarkov SPT 5.0.0` by default, and copies `FlashSuppressor.dll` to `BepInEx\plugins\FlashSuppressor` after a successful build.

To use a different SPT installation, pass its root directory as the `GameDir` MSBuild property.

## Configuration

The plugin configuration is generated under `BepInEx\config` on first launch. It controls muzzle flash disabling, muzzle light intensity, barrel smoke intensity, and residual smoke intensity.
