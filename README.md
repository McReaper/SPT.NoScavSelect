# SPT.NoScavSelect

**SPT 5.0 fork** — The side selection shortcut waits for matchmaker initialization through the IL2CPP task adapter.

Client mod for **SPT 5.0** that skips the PMC/Scav selection screen: pressing **Play** takes you straight to map selection as a PMC.

Port of [vibrantrida/no-scav-select](https://gitlab.com/vibrantrida/no-scav-select) (0BSD), updated for SPT 5.0's IL2CPP client.

## Install

Drop `NoScavSelect.dll` into `<SPT>/BepInEx/plugins/NoScavSelect/`.

## What changed in the SPT 5.0 port

- Raid start now lives on `MatchmakerOperation`. Play still goes through `MainMenuShowOperation.ShowScreen`.
- The port prefixes that Play entry, sets `RaidSettings.Side = Pmc`, waits for `WaitForMatchmakerInitialization`, then calls the side screen's Next handler (`_ShowMatchmakerSideSelectionInternal_b__35_0`). The screen is never built, so:
  - it is skipped every time you press Play;
  - **Back** on the map screen returns to the main menu instead of the side selection screen.
- Only the Play button is intercepted: mods that open the side selection screen themselves still get it.

## Build

Requires the .NET 10 SDK and an SPT 5.0 install.

```sh
dotnet build -c Release -p:GameDir="D:\SPT_5.0"
# add -p:DeployToGame=true to copy the DLL into BepInEx/plugins/NoScavSelect
```

## License

[0BSD](LICENSE.md), same as the original.
