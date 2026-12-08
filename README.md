# Coastal Embark

A Mount &amp; Blade II: Bannerlord mod for the **War Sails** expansion that lets you, the player, embark and sail your fleet exactly like NPC parties do: walk to the coast and click on the water.

## What it does

- **Click on water to sail.** With at least one ship in your party, clicking open water from the coast now issues a naval move order. Your party walks to the shore edge, performs the native embark transition, and sails — the same transition, pathfinding and visuals NPC parties (sea raiders, lords, caravans) already use.
- **No ships = vanilla.** If your party owns zero ships, nothing changes: water keeps showing the vanilla "cannot go there" cursor. The gate used is the native `MobileParty.HasNavalNavigationCapability`, which for the main party is exactly `Ships.Count > 0`.
- **Everything else is native.** Sea battles, storms, ports, anchors, fleet visuals, disembarking by clicking land — all handled by War Sails itself. At sea, clicking the coast to disembark already worked in vanilla and is untouched.

## How it works (two surgical Harmony patches)

1. `NavalDLC.GameComponents.NavalPartyNavigationModel.CanPlayerNavigateToPosition` — vanilla returns `false` whenever the main party is on land and the clicked position is water (this is the disabled cursor). The prefix reroutes that one case through a deliberately permissive path check (`NavigationType.All` invalid-terrain set plus the land→sea region-switch cost — more forgiving than the AI's land/sea-specific terrain sets), while the destination face is still validated for naval navigation, gated on the main party owning at least one ship.
2. `TaleWorlds.CampaignSystem.Party.MobileParty.CheckTransitionParallel` — vanilla contains the condition `(IsMainParty && !IsCurrentlyAtSea)`, which forbids the main party from ever initiating a land→sea transition on its own (that's why you can only set sail from a port menu). A small transpiler neutralizes the `IsMainParty` clause so the main party embarks at the coast like any NPC party. Every other guard is untouched, and the main party's at-sea (disembark) behavior is identical to vanilla.

If a game update changes the code shape, the patches fail safe: the transpiler logs a warning and leaves vanilla behavior intact instead of corrupting anything.

## Requirements

- Mount & Blade II: Bannerlord with the **War Sails DLC** enabled and owned (the mod hard-depends on the `NavalDLC` module; the launcher will refuse to enable it without the DLC)

## Install (as a player)

1. Copy the `module/CoastalEmbark` folder into your game's `Modules` folder, e.g.
   `C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord\Modules\CoastalEmbark`
2. Enable **Coastal Embark** in the Bannerlord launcher (singleplayer mod list), below the DLC modules.
3. In game: buy or capture at least one ship, go to a coast, click the water.

## Optional: MCM toggle

If [Mod Configuration Menu v5](https://www.nexusmods.com/mountandblade2bannerlord/mods/612) is installed,
a **Coastal Embark** section appears in MCM's mod options with one setting:

- **Perks affect prisoner escapes at sea** (default: off). Vanilla halves or disables the
  Mounted Patrols, Keen Sight and Ransom Broker prisoner-escape perks while the party is at sea.
  With this enabled, they apply at sea at full strength, just like on land.

The mod works normally without MCM; the option simply isn't offered.

## Build (for developers)

Requires the .NET SDK (any recent version) and a Bannerlord installation.

```powershell
dotnet build src/CoastalEmbark/CoastalEmbark.csproj -p:GameFolder="C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord"
```

The build outputs `CoastalEmbark.dll` directly into `module/CoastalEmbark/bin/Win64_Shipping_Client/`.

## Publishing to Steam Workshop

The game's official uploader can publish the mod; see [workshop/README.md](workshop/README.md).
In short: download the `workshop` folder, double-click `Publish-Workshop.bat` with Steam running
(first publish), then use `Update-Workshop.bat` with your item ID for future updates.

If the game folder is missing or the DLLs are not found, the project automatically falls back to the
[Bannerlord.ReferenceAssemblies](https://www.nuget.org/packages/Bannerlord.ReferenceAssemblies) NuGet packages
(metadata-only copies of the game's assemblies), so it also builds game-free — that is what the
[CI workflow](.github/workflows/build.yml) does. Each successful run publishes an install-ready
`CoastalEmbark` artifact containing the whole `module/CoastalEmbark` folder with the compiled DLL:
download it from the run page under **Artifacts**, unzip, and drop the folder into `Modules`.

Tagging a version (`v*`, e.g. `v1.0.3`) additionally triggers the
[release workflow](.github/workflows/release.yml), which attaches an install-ready zip
(`CoastalEmbark-<tag>.zip`) to a GitHub Release on the tag's page.

## Known limitations

- Clicking water *immediately* next to the shore (inside the native "dead zone") walks your party to the water's edge instead of embarking — this is native behavior shared with NPC parties; click further out.
- You must be outside a settlement to embark (navmesh pathing needs a valid current face), same as NPCs leaving via a port.
- Developed against the decompiled 1.3.x/1.4.x assemblies; if TaleWorlds reshapes these internals in a future patch, the mod may need updating.

## License

MIT
