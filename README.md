# Core-ServerAssets

Server assets for [Core](https://github.com/PongooDev/CoreV2), the Fortnite private server: one pak per Fortnite
build, holding the game data a server needs, taken from a console build that still has what the PC game strips.

The paks are published as [releases](https://github.com/PongooDev/Core-ServerAssets/releases) of this repository.
[`manifest.json`](manifest.json) says which pak belongs to which build, and [`containers.json`](containers.json) does for
the builds that load their packages from IoStore containers (14.40 on).

**Published so far:** [1.11 (CL-3807424)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3807424),
[2.2 (CL-3841827)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3841827),
[2.4.2 (CL-3870737)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3870737),
[2.5 (CL-3889387)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3889387),
[3.0 (CL-3901517)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3901517),
[3.1.0 (CL-3915963)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3915963),
[3.1.1 (CL-3917250)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3917250),
[3.2 (CL-3935073)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3935073),
[3.3 (CL-3942182)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3942182),
[3.5.1 (CL-4000805)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4000805),
[3.5.2 (CL-4008490)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4008490),
[3.6 (CL-4019403)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4019403),
[4.0 (CL-4039451)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4039451),
[4.1 (CL-4053532)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4053532),
[4.2 (CL-4072250)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4072250),
[4.4.0 (CL-4117433)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4117433),
[4.4.1 (CL-4127312)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4127312),
[4.4.2 (CL-4132537)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4132537),
[4.5 (CL-4159770)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4159770),
[5.00 (CL-4204761)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4204761),
[5.0.1 (CL-4214610)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4214610),
[5.10 (CL-4225813)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4225813),
[5.10 (CL-4240749)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4240749),
[5.21 (CL-4288479)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4288479),
[5.30 (CL-4305896)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4305896),
[5.40 (CL-4352937)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4352937),
[5.41 (CL-4363240)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4363240),
[6.00 (CL-4395664)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4395664),
[6.00 (CL-4402180)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4402180),
[6.01 (CL-4417689)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4417689),
[6.01 (CL-4424678)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4424678),
[6.02 (CL-4442095)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4442095),
[6.02 (CL-4461277)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4461277),
[6.10 (CL-4464155)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4464155),
[6.10.1 (CL-4476098)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4476098),
[6.10 (CL-4480234)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4480234),
[6.20 (CL-4497486)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4497486),
[6.21 (CL-4526925)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4526925),
[6.22 (CL-4543176)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4543176),
[6.30 (CL-4573096)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4573096),
[6.31 (CL-4573279)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4573279),
[7.00 (CL-4629139)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4629139),
[7.10 (CL-4667333)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4667333),
[7.20 (CL-4727874)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4727874),
[7.30 (CL-4834550)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4834550),
[7.40 (CL-5046157)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5046157),
[8.00 (CL-5203069)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5203069),
[8.20 (CL-5625478)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5625478),
[8.30 (CL-5793395)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5793395),
[8.40 (CL-6005771)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6005771),
[8.50 (CL-6058028)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6058028),
[8.51 (CL-6165369)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6165369),
[9.00 (CL-6337466)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6337466),
[9.01 (CL-6428087)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6428087),
[9.10 (CL-6573057)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6573057),
[9.10 (CL-6639283)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6639283),
[9.20 (CL-6822798)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6822798),
[9.21 (CL-6922310)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6922310),
[9.30 (CL-7095426)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7095426),
[9.40 (CL-7315705)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7315705),
[9.41 (CL-7609292)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7609292),
[10.00 (CL-7658179)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7658179),
[10.00 (CL-7704164)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7704164),
[10.10 (CL-7955722)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7955722),
[10.20 (CL-8456527)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8456527),
[10.30 (CL-8569414)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8569414),
[10.31 (CL-8723043)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8723043) and
[10.40 (CL-9380822)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9380822), each with `AIDirector_Fortnite`, `Athena_LocationVolumes` and `Athena_GameplayActors`; and Season 11's
[11.00 (CL-9603448)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9603448),
[11.01 (CL-9728272)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9728272),
[11.10 (CL-9901083)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9901083),
[11.11 (CL-10082788)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10082788),
[11.20 (CL-10297577)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10297577),
[11.20 (CL-10328358)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10328358),
[11.21 (CL-10481509)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10481509),
[11.30 (CL-10708866)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10708866),
[11.31 (CL-10800459)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10800459),
[11.40 (CL-11039906)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11039906),
[11.40 (CL-11109625)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11109625) and
[11.50 (CL-11265652)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11265652), each with `AIDirector_Fortnite` and the Chapter 2 island's Phoebe navmesh (`Apollo_Nav_Gameplay`); Season 11 has no `Athena_LocationVolumes` or `Athena_GameplayActors`; its POI volumes are in `Apollo_LocationVolumes`, which all of them have (re-extracted with rules version 6). Season 12's
[12.00 (CL-11556442)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11556442), [12.10 (CL-11883027)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11883027), [12.20 (CL-12236980)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12236980), [12.21 (CL-12353830)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12353830), [12.30 (CL-12493283)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12493283), [12.30 (CL-12624643)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12624643), [12.40 (CL-12837456)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12837456) and [12.41 (CL-12905909)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12905909) have `AIDirector_Fortnite`, `Apollo_Nav_Gameplay` and `Apollo_LocationVolumes`. [12.50 (CL-13137020)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-13137020) and [12.60 (CL-13315662)](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-13315662) have the first two but no `Apollo_LocationVolumes`. 4.0's also has Save the World's loot tables and `LootQuotaData`. Every full extraction was rebuilt on 2026-11-12 under the extractor's rules version 4: everything cooked for the console's graphics stays out (textures, lighting data, the levels that held them), so a pak doesn't replace what a host's own game shows, except in the levels with a built navmesh. Those are kept whole, because the server needs the navmesh and a PC cook can lack it (6.20 to 6.30's `Deimos_Gameplay`). Paks are wanted for every build, including full extractions to replace these early hand-picked ones. If you have a console build, see
[Making a pak with the extractor](#making-a-pak-with-the-extractor).

## Contents

- [What server assets are](#what-server-assets-are)
- [How a pak is used](#how-a-pak-is-used)
- [Server assets to get](#server-assets-to-get)
- [Published paks](#published-paks)
- [Making a pak with the extractor](#making-a-pak-with-the-extractor)
- [Contributing a pak](#contributing-a-pak)
- [manifest.json](#manifestjson)
- [containers.json](#containersjson)
- [Publishing a pak (maintainer)](#publishing-a-pak-maintainer)

## What server assets are

When Epic cooked the PC game, they left out content that only their own servers used. Some assets are missing
entirely. Others are still there, but with the server-only parts removed. Players never noticed, because the client
never needs that content.

Core runs its game servers from the PC game, so it has the same gaps. For each one, Core has a stand-in: settings
copied from an older build, or shapes it works out from what the PC paks still contain. A stand-in works, but it is
not Epic's data, and some gaps can't be filled at all.

The missing content is still in the same version's console builds:

- **PlayStation 4** builds have the server assets up to Season 12.
- **Xbox** builds have them in every build.

A pak made from those builds puts it back. When the real asset is there, Core uses it and its stand-in steps aside.
The server log says which one is in use.

## How a pak is used

You don't have to do anything. [Core-Launcher](https://github.com/PongooDev/Core-Launcher) does it for anyone who
hosts servers:

1. Before a build's first server starts, the launcher reads `manifest.json`.
2. If there is a pak for that build's changelist, the launcher downloads it and checks its size and SHA-256.
3. It puts the pak in the build's `FortniteGame\Content\Paks` folder as `pakchunkCoreServerAssets-WindowsClient_P.pak`.
   The game's own paks are never touched.
4. Some builds, such as 3.0, sign their paks and refuse to start if a pak has no `.sig` file next to it. For those,
   the manifest lists a sig, and the launcher installs it as `pakchunkCoreServerAssets-WindowsClient_P.sig`. Both
   files are checked before either one is put in place, so a pak is never installed without its sig. This needs
   Core-Launcher 1.0.15 or later. Older launchers install nothing.

Core's pak (and sig) is removed again if the manifest stops listing the build, or if you turn off **Download server assets for
hosted servers** (Settings → Servers). If GitHub can't be reached, the server starts without it.

Players don't need the pak. Only the server uses it.

## Server assets to get

A pak is now a **full data extraction** of a console build, made with
[ServerAssetsExtractor](#making-a-pak-with-the-extractor). It holds every data asset of the build that a dedicated
server could read (item and cosmetic definitions, loot, playlists, game data, AI, quests, abilities, building data,
the levels with server-only volumes, the levels with a built navmesh, server-side Blueprints), not a hand-picked
list. That way server-only data nobody has found yet comes along too. Outside the navmesh levels it holds no
rendering data: no textures, meshes, materials, audio, lighting data or anything else cooked for the console, because
the pak would replace a PC player's own copy of it.

Server-only content found so far includes `AIDirector_Fortnite` (1.10 and later), the POI volumes in
`Athena_LocationVolumes` and `Athena_GameplayActors` (3.0 and later), Chapter 2's in `Apollo_LocationVolumes` (11.00 and later), 4.0's Save the World loot tables
(`LootTierData_Client`, `LootPackages_Client`), `LootQuotaData`, the server loot tier data, and the fiends' navmesh in
`Deimos_Gameplay` (6.20 to 6.30; the 7.10 to 10.40 paks have it too), and the LTM's navmesh in
`Deimos_PlanB_Gameplay` (9.20 to 10.40). A full extraction carries all of them. If you find server-only content the extractor
leaves out, [open an issue](https://github.com/PongooDev/Core-ServerAssets/issues/new?template=missing_server_asset.yml).

Core supports these builds. Each pak must match one of them exactly:

| Build | Changelist |
| --- | --- |
| 1.10 | 3790078 |
| 1.11 | 3807424 |
| 2.1 | 3825894 |
| 2.2 | 3841827 |
| 2.3 | 3847564 |
| 2.4 | 3858292 |
| 2.4.2 | 3870737 |
| 2.5 | 3889387 |
| 3.0 | 3901517 |
| 3.1.0 | 3915963 |
| 3.1.1 | 3917250 |
| 3.2 | 3935073 |
| 3.3 | 3942182 |
| 3.5.1 | 4000805 |
| 3.5.2 | 4008490 |
| 3.6 | 4019403 |
| 4.0 | 4039451 |
| 4.1 | 4053532 |

## Published paks

| Build | Release | Contains | Still wanted for this build |
| --- | --- | --- | --- |
| 1.11 (CL-3807424) | [`cl-3807424`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3807424), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | nothing known (`Athena_LocationVolumes` and `Athena_GameplayActors` are only needed from 3.0); the pak's `DefaultEngine.ini` has no `VersionDisplayName`, so its version is unconfirmed from it |
| 2.2 (CL-3841827) | [`cl-3841827`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3841827), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | nothing known (`Athena_LocationVolumes` and `Athena_GameplayActors` are only needed from 3.0); the pak's `DefaultEngine.ini` has no `VersionDisplayName`, so its version is unconfirmed from it |
| 2.4.2 (CL-3870737) | [`cl-3870737`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3870737), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | nothing known (`Athena_LocationVolumes` and `Athena_GameplayActors` are only needed from 3.0); from a PlayStation 4 build, checked against the Windows 2.4.2 paks (same package format, nearly all files byte-identical), not tested on a server; the pak's `DefaultEngine.ini` has no `VersionDisplayName`, so its version is unconfirmed from it |
| 2.5 (CL-3889387) | [`cl-3889387`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3889387), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | nothing known (`Athena_LocationVolumes` is only needed from 3.0); from a PlayStation 4 build, checked against the Windows 2.5 paks (same package format, nearly all files byte-identical), not tested on a server |
| 3.0 (CL-3901517) | [`cl-3901517`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3901517), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.1.0 (CL-3915963) | [`cl-3915963`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3915963), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.1.1 (CL-3917250) | [`cl-3917250`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3917250), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.2 (CL-3935073) | [`cl-3935073`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3935073), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.3 (CL-3942182) | [`cl-3942182`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-3942182), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.5.1 (CL-4000805) | [`cl-4000805`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4000805), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.5.2 (CL-4008490) | [`cl-4008490`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4008490), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 3.6 (CL-4019403) | [`cl-4019403`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4019403), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors` | the server loot tier data, `LootQuotaData` |
| 4.0 (CL-4039451) | [`cl-4039451`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4039451), pak and sig | `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data |
| 4.1 (CL-4053532) | [`cl-4053532`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4053532), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data |
| 4.2 (CL-4072250) | [`cl-4072250`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4072250), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data |
| 4.4.0 (CL-4117433) | [`cl-4117433`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4117433), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data |
| 4.4.1 (CL-4127312) | [`cl-4127312`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4127312), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; the pak's `DefaultEngine.ini` still reads 4.4.0, as the build ships it |
| 4.4.2 (CL-4132537) | [`cl-4132537`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4132537), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; the pak's `DefaultEngine.ini` reads 4.4.0, as the build ships it |
| 4.5 (CL-4159770) | [`cl-4159770`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4159770), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data |
| 5.00 (CL-4204761) | [`cl-4204761`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4204761), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 5.0.1 (CL-4214610) | [`cl-4214610`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4214610), pak and sig | The same pak as 5.00 (CL-4204761), byte for byte, under its own CL (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh) | the CL is the archived PC build's of the same version, not tested on a server |
| 5.10 (CL-4225813) | [`cl-4225813`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4225813), pak and sig | The same pak as 5.10 (CL-4240749), byte for byte, under its own CL (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh) | the CL is the archived PC build's of the same version, not tested on a server |
| 5.10 (CL-4240749) | [`cl-4240749`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4240749), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 5.21 (CL-4288479) | [`cl-4288479`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4288479), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 5.30 (CL-4305896) | [`cl-4305896`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4305896), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 5.40 (CL-4352937) | [`cl-4352937`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4352937), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 5.41 (CL-4363240) | [`cl-4363240`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4363240), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 5 yet, so it's untested on a server |
| 6.00 (CL-4395664) | [`cl-4395664`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4395664), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.00 (CL-4402180) | [`cl-4402180`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4402180), pak and sig | The same pak as 6.00 (CL-4395664), byte for byte, under its own CL (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh): a full data extraction, including `BP_IslandServerOnly`, the floating island's server half | the server loot tier data; checked against the Windows CL-4402180 paks (same package format; after the first rebuild, 31,452 of its 31,501 packages were byte-identical to the build's own and 16 server-only and not in the build; the navmesh rebuild adds 13 levels with a built navmesh) and boot-tested on a CL-4402180 server, before and after each rebuild. Two Shadow Stone Blueprints (`DA_SpookyMist`, `GA_SpookyMist_PassiveSetup`) are the earlier revision: CL-4402180's own copies add a knocked-down (DBNO) check that the pak's copies replace |
| 6.01 (CL-4417689) | [`cl-4417689`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4417689), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.01 (CL-4424678) | [`cl-4424678`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4424678), pak and sig | The same pak as 6.01 (CL-4417689), byte for byte, under its own CL (rules version 4, with its levels that have a built navmesh): a full data extraction, including `BP_IslandServerOnly`, the floating island's server half | the server loot tier data; checked against the Windows CL-4424678 paks (same package format; 62,940 of its 63,042 files byte-identical to the build's own, which is 31,463 of the 31,498 packages in both, and 16 packages server-only and not in the build) and boot-tested on CL-4424678 servers, Battle Royale and Save the World. Three Blueprints are another revision, and the pak's copies replace the build's own: Disco Domination's dance floor pieces (`BP_BuilderGridFloor`, `BP_BuilderGridWall`) set `bIsDynamic` and turn off their mesh's distance field lighting, and a Save the World foliage prop (`BP_TRV_HAF_MansionRoots_01`) sets its attribute init keys, where CL-4424678's own copies leave these at their defaults |
| 6.02 (CL-4442095) | [`cl-4442095`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4442095), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.02 (CL-4461277) | [`cl-4461277`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4461277), pak and sig | The same pak as 6.02 (CL-4442095), byte for byte, under its own CL (rules version 4, with its levels that have a built navmesh): a full data extraction, including `BP_IslandServerOnly`, the floating island's server half | the server loot tier data; checked against the Windows CL-4461277 paks (same package format; 63,170 of its 63,284 files byte-identical to the build's own, which is 31,578 of the 31,612 packages in both, every Disco Domination package among them, and 16 packages server-only and not in the build) and boot-tested on a CL-4461277 Battle Royale server against a boot without it. Two Save the World props are the earlier revision, and the pak's copies replace the build's own: an ore vein (`Tiered_ResourceVein_Child`) and a Halloween quest's stocks (`BP_TRV_GothicRuins_Stocks_01`) lack the health tier CL-4461277 gave them and take their parent's (ore vein base health 600 instead of 400, stocks 30 instead of 45); no Battle Royale level or asset uses either. The 7 packages of the Durrburger PJs outfit couldn't be compared: the build keeps them in an encrypted pak whose key isn't known here |
| 6.10 (CL-4464155) | [`cl-4464155`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4464155), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.10.1 (CL-4476098) | [`cl-4476098`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4476098), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.10 (CL-4480234) | [`cl-4480234`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4480234), pak and sig | The same pak as 6.10 (CL-4464155), byte for byte, under its own CL, the latest of the three 6.10 builds (rules version 4, with its levels that have a built navmesh): a full data extraction, including `BP_IslandServerOnly`, the floating island's server half. The 6.10.1 (CL-4476098) pak is the same but for one level's `.uexp` | the server loot tier data; checked against the Windows CL-4480234 paks (same package format; 62,163 of its 62,272 files byte-identical to the build's own, which is 31,074 of the 31,104 packages in both, and 16 packages server-only and not in the build) and boot-tested on CL-4480234 servers, Battle Royale and Save the World, against a boot without it. No Blueprint is in another revision than the build's own: the vending machine, Quadcrasher, spectating and island packages it shares with the build are the build's own bytes. 9 packages of one outfit (`CID_228_Athena_Commando_M_Vampire`) aren't in this copy of the build, so they couldn't be compared |
| 6.20 (CL-4497486) | [`cl-4497486`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4497486), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.21 (CL-4526925) | [`cl-4526925`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4526925), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.22 (CL-4543176) | [`cl-4543176`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4543176), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.30 (CL-4573096) | [`cl-4573096`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4573096), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 6.31 (CL-4573279) | [`cl-4573279`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4573279), pak and sig | Full data extraction (rules version 4, rebuilt 2026-11-12, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 6 yet, so it's untested on a server |
| 7.00 (CL-4629139) | [`cl-4629139`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4629139), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; MrPodge6's pak ([#22](https://github.com/PongooDev/Core-ServerAssets/issues/22)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 7 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 7.00.0 |
| 7.10 (CL-4667333) | [`cl-4667333`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4667333), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#23](https://github.com/PongooDev/Core-ServerAssets/issues/23)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 7 yet, so it's untested on a server; the pak's `DefaultEngine.ini` still reads 7.00.0, as the build ships it, but it has 7.10's 14 Days of Fortnite content, which the 7.00 pak lacks |
| 7.20 (CL-4727874) | [`cl-4727874`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4727874), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#23](https://github.com/PongooDev/Core-ServerAssets/issues/23)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 7 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 7.20.0 |
| 7.30 (CL-4834550) | [`cl-4834550`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-4834550), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#23](https://github.com/PongooDev/Core-ServerAssets/issues/23)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 7 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 7.30.0 |
| 7.40 (CL-5046157) | [`cl-5046157`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5046157), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#23](https://github.com/PongooDev/Core-ServerAssets/issues/23)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 7 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 7.40.0 |
| 8.00 (CL-5203069) | [`cl-5203069`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5203069), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.00.0 |
| 8.20 (CL-5625478) | [`cl-5625478`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5625478), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.20.0 |
| 8.30 (CL-5793395) | [`cl-5793395`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-5793395), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.30.0 |
| 8.40 (CL-6005771) | [`cl-6005771`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6005771), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.40.0 |
| 8.50 (CL-6058028) | [`cl-6058028`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6058028), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.50.0 |
| 8.51 (CL-6165369) | [`cl-6165369`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6165369), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#24](https://github.com/PongooDev/Core-ServerAssets/issues/24)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 8 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 8.51.0 |
| 9.00 (CL-6337466) | [`cl-6337466`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6337466), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.00.0 |
| 9.01 (CL-6428087) | [`cl-6428087`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6428087), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.01.0 |
| 9.10 (CL-6573057) | [`cl-6573057`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6573057), pak and sig | The same pak as 9.10 (CL-6639283) (below), byte for byte, published under the earlier 9.10 changelist on the owner's request (2026-12-05); Creative prefabs need it (CoreV2 #914) | not compared with CL-6573057's own paks and not boot-tested on it |
| 9.10 (CL-6639283) | [`cl-6639283`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6639283), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.10.0 |
| 9.20 (CL-6822798) | [`cl-6822798`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6822798), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.20.0 |
| 9.21 (CL-6922310) | [`cl-6922310`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-6922310), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.21.0 |
| 9.30 (CL-7095426) | [`cl-7095426`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7095426), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.30.0 |
| 9.40 (CL-7315705) | [`cl-7315705`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7315705), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.40.0 |
| 9.41 (CL-7609292) | [`cl-7609292`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7609292), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#25](https://github.com/PongooDev/Core-ServerAssets/issues/25)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 9 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 9.41.0 |
| 10.00 (CL-7658179) | [`cl-7658179`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7658179), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.00.0 |
| 10.00 (CL-7704164) | [`cl-7704164`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7704164), pak and sig | The 10.00 (CL-7658179) pak through `filter` (rules version 4) without `Device_Floor_NoWeaponZone` and `GE_Device_Floor_NoWeaponZone`, the only two packages CL-7704164's PC cook changed, so a host keeps its own; with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; from Ducki67's PlayStation 4 10.00 build ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)); every other file is byte-identical to CL-7704164's PC copy or is server data the PC cook strips; not boot-tested with the pak installed |
| 10.10 (CL-7955722) | [`cl-7955722`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-7955722), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `Athena_Nav_Mall` (a Battle Royale level with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.10.0 |
| 10.20 (CL-8456527) | [`cl-8456527`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8456527), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `Athena_Nav_Mall` (a Battle Royale level with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.20.0 |
| 10.30 (CL-8569414) | [`cl-8569414`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8569414), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `Athena_Nav_Mall` and `Athena_EmptyTest` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.30.0 |
| 10.31 (CL-8723043) | [`cl-8723043`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-8723043), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `Athena_Nav_Mall` and `Athena_EmptyTest` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.31.0 |
| 10.40 (CL-9380822) | [`cl-9380822`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9380822), pak and sig | Full data extraction (rules version 4, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Athena_LocationVolumes`, `Athena_GameplayActors`, `Deimos_Gameplay` (the fiends' navmesh), `Deimos_PlanB_Gameplay` (the LTM's navmesh), `Athena_Nav_Mall`, `Athena_EmptyTest` (Battle Royale levels with a built navmesh; `Athena_Crucible` was filtered out on 2026-12-01 with rules version 5, its PS4 landscape crashed PC clients, CoreV2 #829), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#27](https://github.com/PongooDev/Core-ServerAssets/issues/27)), from a PlayStation 4 build, so the CL is the archived PC build's of the same version, and Core doesn't support Season 10 yet, so it's untested on a server; the pak's `DefaultEngine.ini` reads 10.40.0 |
| 11.00 (CL-9562734) | [`cl-9562734`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9562734), pak and sig | The same pak as 11.00 (CL-9603448), byte for byte, under its own CL, republished with it on 2026-12-06 (#31): rules version 6, so with `Apollo_LocationVolumes` and without `Athena_Crucible`; published under the earlier 11.00 changelist on the owner's request (2026-12-01); not boot-tested on CL-9562734 |
| 11.00 (CL-9603448) | [`cl-9603448`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9603448), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.00.0 |
| 11.01 (CL-9728272) | [`cl-9728272`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9728272), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.01.0 |
| 11.10 (CL-9901083) | [`cl-9901083`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-9901083), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.10.0 |
| 11.11 (CL-10082788) | [`cl-10082788`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10082788), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.11.0 |
| 11.20 (CL-10297577) | [`cl-10297577`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10297577), pak and sig | The same pak as 11.20 (CL-10328358), byte for byte, under its own CL, republished with it on 2026-12-06 (#31): rules version 6, so with `Apollo_LocationVolumes` and without `Athena_Crucible`; the original 11.20 changelist, the PC build Core runs; not boot-tested on CL-10297577 with this pak |
| 11.20 (CL-10328358) | [`cl-10328358`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10328358), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.20.0 |
| 11.21 (CL-10481509) | [`cl-10481509`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10481509), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.21.0 |
| 11.30 (CL-10708866) | [`cl-10708866`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10708866), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.30.0 |
| 11.31 (CL-10800459) | [`cl-10800459`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-10800459), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.31.0 |
| 11.40 (CL-11039906) | [`cl-11039906`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11039906), pak and sig | The same pak as 11.40 (CL-11109625), byte for byte, under the PC build's CL that Core runs (rules version 6): a full data extraction, with `AIDirector_Fortnite`, `Apollo_LocationVolumes`, `Apollo_Nav_Gameplay`, `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island`, `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; published 2026-12-07 because CL-11039906 servers ran without a pak (no Phoebe navmesh, bot cosmetics or AI director). Not boot-tested on CL-11039906 |
| 11.40 (CL-11109625) | [`cl-11109625`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11109625), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.40.0 |
| 11.50 (CL-11265652) | [`cl-11265652`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11265652), pak and sig | Full data extraction (rules version 6; no `Athena_Crucible`), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's re-extraction ([#31](https://github.com/PongooDev/Core-ServerAssets/issues/31), replaces the #28 pak), from a PlayStation 4 build, so the CL is the archived PC build's of the same version; ServerAssetsExtractor 3.1.4 with rules version 6, `verify` and `filter` pass and `filter` leaves the pak and sig byte-identical; the submitter reports the pak's ini reads 11.50.0 |
| 12.00 (CL-11556442) | [`cl-11556442`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11556442), pak and sig | Full data extraction (made with 3.1.0; passes rules version 6 unchanged, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; MrPodge6's pak ([#29](https://github.com/PongooDev/Core-ServerAssets/issues/29)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the pak's ini reads 12.00.0 |
| 12.10 (CL-11883027) | [`cl-11883027`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-11883027), pak and sig | Full data extraction (made with 3.1.0; passes rules version 6 unchanged, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; MrPodge6's pak ([#30](https://github.com/PongooDev/Core-ServerAssets/issues/30)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the pak's ini reads 12.10.0 |
| 12.20 (CL-12236980) | [`cl-12236980`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12236980), pak and sig | Full data extraction (made with 3.1.4; passes rules version 6, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#32](https://github.com/PongooDev/Core-ServerAssets/issues/32)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the submitter reports the pak's ini reads 12.20.0 |
| 12.21 (CL-12353830) | [`cl-12353830`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12353830), pak and sig | Full data extraction (made with 3.1.4; passes rules version 6, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#32](https://github.com/PongooDev/Core-ServerAssets/issues/32)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the submitter reports the pak's ini reads 12.21.0 |
| 12.30 (CL-12493283) | [`cl-12493283`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12493283), pak and sig | The same pak as 12.30 (CL-12624643) (below), byte for byte, published under the earlier 12.30 changelist on the owner's approval (2026-12-14, [Core-Launcher #32](https://github.com/PongooDev/Core-Launcher/issues/32)) | not compared with CL-12493283's own paks and not boot-tested on it |
| 12.30 (CL-12624643) | [`cl-12624643`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12624643), pak and sig | Full data extraction (made with 3.1.4; passes rules version 6, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#32](https://github.com/PongooDev/Core-ServerAssets/issues/32)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the submitter reports the pak's ini reads 12.30.0 |
| 12.40 (CL-12837456) | [`cl-12837456`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12837456), pak and sig | Full data extraction (made with 3.1.4; passes rules version 6, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#32](https://github.com/PongooDev/Core-ServerAssets/issues/32)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the submitter reports the pak's ini reads 12.40.0 |
| 12.41 (CL-12905909) | [`cl-12905909`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-12905909), pak and sig | Full data extraction (made with 3.1.4; passes rules version 6, so `Athena_Crucible` isn't in it, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; Ducki67's pak ([#32](https://github.com/PongooDev/Core-ServerAssets/issues/32)), from a PlayStation 4 build, so the CL is the PC build's of the same version, and Core supports this build; the submitter reports the pak's ini reads 12.41.0 |
| 12.50 (CL-13137020) | [`cl-13137020`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-13137020), pak and sig | Full data extraction (made with 3.1.4; filtered under rules version 6 to leave out the console-cooked `Athena_Crucible` level, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData`; no `Apollo_LocationVolumes` (Chapter 2's POI volumes) | the server loot tier data; MrPodge6's pak ([#33](https://github.com/PongooDev/Core-ServerAssets/issues/33)), from a PlayStation 4 build, so the CL is the PC build's of the same version; Core has 12.50 in development; the submitter reports the pak has no apollo POI locations |
| 12.60 (CL-13315662) | [`cl-13315662`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-13315662), pak and sig | Full data extraction (made with 3.1.0; filtered under rules version 6 to leave out the console-cooked `Athena_Crucible` level, with its levels that have a built navmesh), with `AIDirector_Fortnite`, `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `Apollo_LocationVolumes` (Chapter 2's POI volumes, taken from 12.61's pak), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data and POI volumes; MrPodge6's pak ([#34](https://github.com/PongooDev/Core-ServerAssets/issues/34)), from a PlayStation 4 build, so the CL is the PC build's of the same version; the extraction had no `Apollo_LocationVolumes`, so on 2026-12-20 the pak was republished with 12.61 (CL-13498980)'s copy of that level added (owner's decision; same 136 volume names as 12.60's PC level, positions not compared), not boot-tested with it |
| 12.61 (CL-13498980) | [`cl-13498980`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-13498980), pak and sig | Full data extraction (made with 3.1.0; passes rules version 6 as submitted, with its levels that have a built navmesh, 4 of which also hold platform-cooked data), with `AIDirector_Fortnite`, `Apollo_LocationVolumes` (Chapter 2's POI volumes), `Apollo_Nav_Gameplay` (the Phoebe navmesh for the Chapter 2 island), `Athena_EmptyTest` and `Athena_DADBRO_Apollo_Island` (Battle Royale levels with a built navmesh), `LootTierData_Client`, `LootPackages_Client`, `LootQuotaData` | the server loot tier data; MarvelcoCode's pak ([#36](https://github.com/PongooDev/Core-ServerAssets/issues/36)), from a PlayStation 4 build, so the CL is the PC build's of the same version, untested on a server |
| 14.40 (CL-14550713) | [`cl-14550713`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-14550713), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 831 Creative prefabs and 22,549 of their props, the island's Phoebe navmesh (`Apollo_Nav_Gameplay`, 14.50's, which fits 14.40's island), `AIDirector_Fortnite` and `Deimos_AIDirector`. Taken with 3.3.0 from a 14.50 container, from a friend of MrPodge6. The files whose names end in `-3` replace the earlier ones: the `-2` ones lacked the navmesh, and in the first ones 109 prefabs lacked pieces. Started on a headless 14.40 server in Battle Royale (Creative with the `-2` files only), no match played | the server loot tier data, `LootQuotaData`, the player bots' data; 14.40's own Apollo location volumes are kept; `PPID_BP_TRV_HAF_Garlic`, whose class in 14.50 14.40 lacks |
| 14.50 (CL-14643651) | [`cl-14643651`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-14643651), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 841 Creative prefabs and 22,693 of their props, the island's Phoebe navmesh (`Apollo_Nav_Gameplay`), the player bots' data (`BP_PhoebeManager` and `BP_PhoebeManager_Arsenic`, their item tables, names and lists of cosmetics, `MangMMRSpawning`), the two game modes and 19 Midas' Revenge playlists that name that manager, `AIDirector_Fortnite`, `Deimos_AIDirector`, `Apollo_LocationVolumes` with their brushes, and Save the World's `LootTierData_Client`, `LootPackages_Client`, `PhoenixLootTierData_Client`, `PhoenixLootPackages_Client` and `LootQuotaData`. Taken with 3.3.0 from a 14.50 container, from a friend of MrPodge6. The files whose names end in `-2` replace the first ones, which lacked the navmesh and the bots' data. Started on a headless 14.50 server in Creative and Battle Royale (Save the World with the first files only), no match played | the navmesh of `Athena_Crucible` (landscape and textures inside) and of ten levels that weren't tested |
| 14.60 (CL-14786821) | [`cl-14786821`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-14786821), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 841 Creative prefabs and 22,693 of their props, the island's Phoebe navmesh (`Apollo_Nav_Gameplay`), the player bots' data (`BP_PhoebeManager`, its item table, names and lists of cosmetics, `MangMMRSpawning`), the two game modes that name that manager, `AIDirector_Fortnite`, `Deimos_AIDirector`, `Apollo_LocationVolumes` with their brushes, and Save the World's `LootTierData_Client`, `LootPackages_Client`, `PhoenixLootTierData_Client`, `PhoenixLootPackages_Client` and `LootQuotaData`. Taken with 3.4.0 from the same 14.50 container, from a friend of MrPodge6; `Athena_GameMode`, `Playspace_GameMode`, `Apollo_Nav_Gameplay` and `Apollo_LocationVolumes` were adapted to 14.60's class layouts. Started on headless 14.60 servers in Battle Royale, Creative and Save the World, no match played. | Midas' Revenge's playlists and bot data, which 14.60 no longer has; 44 cave, elevation and shoreline props that are new in 14.60 have no record |
| 15.00 (CL-14835335) | [`cl-14835335`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-14835335), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 703 Creative prefabs and galleries and 22,836 of their props, nothing else. Taken with the extractor on `main` after 3.5.0 from the Xbox build of 15.10 (CL-14959535) that 15.10's own container comes from. Only what 15.00 has too: apart from the record (and links back to 15.10's new prefabs) the packages are the same as 15.00's. Started on a headless 15.00 server in Creative (789 of 850 prefabs, devices and islands have every piece, 649 without the container) and in Battle Royale, nobody played on it | the islands and devices; the 18 prefabs and 2 devices that are new in 15.10; 45 prefabs that name a prop or class only 15.10 has, and 14 whose 15.10 record is short: Core still builds 56 of those 59 from the game's levels, three stay empty (`PID_CP_Igloo_XL_Hotel_a`, `PID_CP_WeepingWoods_L_Center_a`, `PID_019_PG_Tilted_S_Commercial_a`); the navmesh, bots' data, location volumes and loot tables |
| 15.10 (CL-15014719) | [`cl-15014719`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-15014719), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 870 Creative prefabs and 23,820 of their props, the island's Phoebe navmesh (`Apollo_Nav_Gameplay`), the player bots' data (`BP_PhoebeManager`, its item table, names and lists of cosmetics, `MangMMRSpawning`), the two game modes that name that manager, `AIDirector_Fortnite`, `Deimos_AIDirector`, `Apollo_LocationVolumes` and seven smaller levels with their volumes' brushes, the builders behind the Port-a-Fort, the presents and the like, and Save the World's `LootTierData_Client`, `LootPackages_Client`, `PhoenixLootTierData_Client`, `PhoenixLootPackages_Client` and `LootQuotaData`. Taken with 3.5.0 from an Xbox build of 15.10 (CL-14959535). Tested on headless 15.10 servers: eight starts in Battle Royale and one match of player bots alone (13 minutes), nobody played it; Creative and Save the World not started. | 19 small levels (the holiday trees, Snowmando's outposts, three arena floors, Car Man's): the rules leave them out for the HLOD actors in them (render data), and Core places their location volumes itself; 26 Save the World mission Blueprints; the earlier 15.10 build (CL-14937640) has no container |
| 15.20 (CL-15070882) | [`cl-15070882`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-15070882), pak, sig, utoc and ucas | 15.10's container (from the Xbox build CL-14959535) made to fit 15.20 ([`containers.json`](containers.json)): the same records of 870 Creative prefabs and 23,820 of their props, bots' data, builders, small levels and Save the World tables. 15 packages were written again, as 15.20 added a property to `UPrimitiveComponent` and one to `NiagaraComponent`. Tested on headless 15.20 servers: Battle Royale, 4 minutes of a match of player bots alone (a crash that is not the container's ended it), and Creative with every prefab loaded: 807 have all the pieces the game counts, 63 lack a few. Nobody played it; Save the World not started. | `Apollo_Nav_Gameplay` and `Apollo_LocationVolumes` (15.10's island: Core builds the navmesh and places the volumes itself), `Apollo_9x12_ArenaFloor_005`; and what 15.10's leaves out |
| 15.21 (CL-15083856) | [`cl-15070882`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-15070882), 15.20's files | The same container as 15.20's ([`containers.json`](containers.json)): the 24,707 of its packages that both PC builds have are the same byte for byte, and no class the other 65 use has a new layout. Tested on two headless 15.21 servers: Creative with every prefab loaded (the same 807 complete and 63 a few pieces short as on 15.20) and the Battle Royale island, which got ready without an error. No match and no game client yet; Save the World not started. | As 15.20's |
| 15.30 (CL-15341163) | [`cl-15341163`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-15341163), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 706 Creative prefabs and galleries, the island's Phoebe navmesh (`Apollo_Nav_Gameplay`), the player bots' data (`BP_PhoebeManager` and Mando's Bounty's `BP_PhoebeManager_Vendetta`, their item tables, names and lists of cosmetics, `MangMMRSpawning`), the two game modes and the 12 Mando's Bounty playlists that name those managers, `AIDirector_Fortnite`, `Deimos_AIDirector`, `Apollo_LocationVolumes` and seven smaller levels with their volumes' brushes, the builders behind the Port-a-Fort, the presents and the like, and five Save the World tables, now under `/SaveTheWorld/`. Taken with the extractor on `main` after 3.5.0 from an Xbox build of 15.30 (CL-15306522), an earlier changelist than the PC's: every value both copies have is the same, apart from links to what the PC build lacks, the case of five names and file offsets. Tested on headless 15.30 servers: one Battle Royale start and 12 minutes of a match of player bots alone, without an error. No match with players, no Creative, no Mando's Bounty and no Save the World yet. | The props' records and 183 prefabs, as the PC build has the same packages whole; the DADBRO island (its navmesh is empty in this build); 23 levels with HLOD actors or other render data, whose places Core sets itself; 26 of Save the World's mission Blueprints and its zones |
| 16.00 (CL-15685441) | [`cl-15685441`](https://github.com/PongooDev/Core-ServerAssets/releases/tag/cl-15685441), pak, sig, utoc and ucas | A container ([`containers.json`](containers.json)) with the records of 706 Creative prefabs, galleries and devices only, 15.30's as they are (from the Xbox build of 15.30, CL-15306522): 16.00's own packages of them have the same properties without the record. It needs a Core build newer than 2026-12-31 (the server mounts it only with that). Tested on headless 16.00 servers in Creative: 832 of the game's 897 playsets have every piece the game counts, 52 lack some (34 of them islands), 12 are empty, 1 doesn't load; nine were placed (eight whole, `PID_019_PG_Props_S_Nature_b` with 31 of 40 pieces), and a save and a load brought them back. One whole Battle Royale match of player bots ran with it. No real players yet, and no game client had it installed. | Everything else in 15.30's container: its island, bots' data and loot tables aren't 16.00's; `PID_CP_Ocean_Gallery_h` and `PID_CP_Ocean_Gallery_i`, which are newer than 15.30. The props' records and 189 playsets, as the PC build has them itself |

The first 3.0 pak ([#1](https://github.com/PongooDev/Core-ServerAssets/issues/1)) only had `Athena_LocationVolumes`,
because it came from a PS4 patch PKG, which carries only the changed blocks. MrPodge6's pak
([#2](https://github.com/PongooDev/Core-ServerAssets/issues/2)), from a PS4 3.0 build, replaced it with all three
assets. Only the server loot tier data and `LootQuotaData` are still wanted for 3.0.

MrPodge6's 3.1.1 pak ([#8](https://github.com/PongooDev/Core-ServerAssets/issues/8)) is byte-identical to the 3.1.0 one,
so 3.1.1 did not change these assets. Paks are per changelist and a launcher installs a pak only for an exact
changelist match, so 3.1.1 has its own release and manifest entry.

90sNath's 4.0 pak ([#10](https://github.com/PongooDev/Core-ServerAssets/issues/10)), from a PS4 4.0 build, is the first with Save the World's loot tables (`LootTierData_Client`, `LootPackages_Client`) and `LootQuotaData`. Only the server loot tier data is still wanted for 4.0.

## Making a pak with the extractor

ServerAssetsExtractor reads a Fortnite build's paks and writes a ready-to-submit server-assets pak of its data. It
only reads the build; it never changes it.

**The rule it follows: don't take anything a dedicated server obviously won't need, and never anything cooked for
the console's graphics or audio.** When in doubt, it keeps a pure-data asset and drops a presentation one.

Use version **3.1.0 or later**. Paks from 3.0.0 lack the levels with a built navmesh, which a server needs and a PC
cook can lack (6.20's `Deimos_Gameplay`). Paks from earlier versions carried console lighting data and a
console-format texture; the check of version 3 and later fails such a pak.

### Step by step

1. Download `ServerAssetsExtractor.exe` from the
   [extractor release](https://github.com/PongooDev/Core-ServerAssets/releases/tag/extractor-v3.5.0). It is a single
   Windows exe; you don't need .NET or anything else.
2. Get a console build of the **same version and changelist** as a PC build Core supports (see
   [the list](#server-assets-to-get)): a PlayStation 4 build for Season 12 and earlier, or an Xbox build for any
   season. It must be the full build, not a patch PKG (a patch only carries the changed blocks). Unpacking the
   console package is up to you; [ServerAssets-OGFN](https://github.com/MarvelcoCode/ServerAssets-OGFN) explains how.
   Console patch numbers aren't Fortnite version numbers: PS4 patch 01.30 is Fortnite 1.9, for example.
3. Double-click `ServerAssetsExtractor.exe`. When it asks, drag the build's folder (the one with `FortniteGame` in
   it, or its `Paks` folder) into the window and press Enter. You can also drop the folder onto the exe.
4. Wait. It finds the paks, the changelist, the engine version and the AES key by itself where it can, then reads
   every package (a minute or two on a fast disk) and writes the pak (about 285 MB for a Season 2 build, 380 MB for
   6.00). A console build usually doesn't say its changelist: then it asks, and offers the changelist of the
   version the paks name when only one build of that version is known. Check it against the PC build you are
   matching before you press Enter.
5. It checks the pak it made and ends with **Done**. Next to the exe there is now a
   `ServerAssets-<version>-CL-<changelist>` folder with four files:
   - `ServerAssets-<version>-CL-<changelist>.pak`, the pak
   - `ServerAssets-<version>-CL-<changelist>.sig`, its signature file
   - `contents.txt`, every package in the pak
   - `report.txt`, what was kept and left out, and by which rule
6. Submit them: see [Contributing a pak](#contributing-a-pak).

### The AES key

Fortnite's paks are encrypted, and a console build uses the same key as the PC build of the same version. The
extractor looks for it in this order:

1. `--aes <64 hex digits>`, if you give it;
2. [FModel](https://fmodel.app)'s settings (`%APPDATA%\FModel\AppSettings.json`): the key FModel has for that build's
   folder, or else any key FModel knows that opens the paks (so having the matching PC build set up in FModel is
   enough);
3. it asks you to paste it (what you type isn't shown).

The key is never printed, logged or written to any file. Don't post it in an issue.

### What it includes

It reads the header of every package. First it looks at **every export** in it: a package with anything cooked for
the console's graphics, audio or physics is left out, whatever else it holds (see below). Then it judges the package
by its main export's class:

- **Kept:** data tables and curve tables, item and cosmetic definitions and every other data asset, playlists, game
  data, loot, AI (behavior trees, EQS, the AI director), quests, abilities and gameplay effects, building data,
  server-side Blueprints, the levels with a built navmesh and the levels listed in `keepLevelPaths` (see below), nav
  areas and nav filters, string tables, and the platform-neutral `Default*.ini` and `Base*.ini` config.
- **Left out:** every package with a platform-cooked export, wherever it is (a level with a built navmesh excepted,
  see below): textures of any kind (including
  `CurveLinearColorAtlas`, a texture made from color curves), meshes, materials and material instances, audio,
  fonts, particle and Niagara systems, a level's lighting build data (`MapBuildDataRegistry`, in `*_BuiltData` or
  inside the `.umap`), HLOD proxies, landscape and reflection capture data, PhysX binary data
  (`PhysicsSerializer`), shader caches, and any package with bulk data (`.ubulk`/`.uptnl`). Also left out: maps
  (see below), animations, physics assets, VFX, camera shakes, movies and media, UI (widgets, HUD, icons, brushes,
  everything under `/UI/`), the frontend and lobby, HLOD content, editor-only engine content, platform-named assets
  (PS4, Xbox and the like), and input, scalability and device-profile config.

Console-only and render-only content is left out on purpose. The pak mounts over the game's own files, on the server
and on a player's game that shares the build folder, so a console-cooked texture, mesh or level would replace the PC
one: a console texture is in the console's own pixel layout, and console lighting data doesn't fit the PC renderer.
Leaving a package out never removes it: the PC paks' own copy is used, and a kept Blueprint or data asset that refers
to a left-out texture gets the PC texture. Don't add that content back. The extractor's own check (`verify`) fails a
pak that has any of it, outside a level kept for its navmesh.

**Maps are left out by default.** A dedicated server loads its maps from the game's own paks, and a console copy of a
level would replace the PC level (its meshes, lights and the rest) on a shared install. On the 4.0 PC build, 1,086
maps (such as `Athena_Terrain`) were 568 MB of the pak. Two kinds of level are kept anyway:

- **Levels with a built navmesh** (`"keepNavMeshLevels": true`), decided before every other rule. A level whose
  navmesh actor (`RecastNavMesh`, `AthenaNavMesh`, `FortNavMesh` and the like) or navmesh data chunk holds built
  Recast tiles is kept whole, even with console lighting (`MapBuildDataRegistry`) or PhysX data inside it, and with
  its bulk data if it has any. **Such a level overrides the client's copy**, on the server and on a host's own game
  that plays from the same folder. It is kept anyway because the server's AI walks on the built navmesh and a PC
  cook can lack it: the client cook leaves out navigation data the client doesn't use. 6.20 to 6.30's
  `Deimos_Gameplay` is the case found so far. Its PC copy has the fiends' navigation setup (`AthenaNavSystemConfig`
  with the `Fiend` agent, the bounds and modifier volumes, 26 nav links) but no `AthenaNavMesh`, so a server has no
  navmesh for the fiends; the console copy is the same level plus `AthenaNavMesh-Fiend`, 66 MB of tiles. Only levels
  with built tiles count (`"navMeshLevelMinTiles": 1`): a navmesh actor nothing was built into, as in many Save the
  World zones, is no reason to replace a level. `report.txt` lists every navmesh actor with its tiles, and `verify`
  notes the kept levels that hold console lighting or PhysX data.
  **A level with render data a PC client can't load is not kept** (`navMeshLevelRefuseExportClasses`, rules
  version 5): shader maps (materials, landscape material instances), textures (lightmaps included), meshes,
  landscape, particles, audio and fonts. The PC copy is used for it. 10.40's PS4 `Athena_Crucible` (landscape and its
  material instances) replaced the PC level for a host's own game, and the client stopped on The Combine with
  `FShaderResource::InitRHI got platform SF_PS4 but it is not compatible with PCD3D_SM5`
  ([CoreV2 #829](https://github.com/PongooDev/CoreV2/issues/829)). `verify` fails a pak from older rules that still
  has such a level; run `filter` on it.
- **The levels in `keepLevelPaths`** in `rules.json`: `Athena_LocationVolumes` and `Athena_GameplayActors`, which
  carry server-only POI volumes the PC cook strips. Add a `/Game/...` level name there to keep another.

To keep every map, pass `--include-maps` or set `"includeMaps": true` in `rules.json`; platform-cooked levels without
a navmesh are still left out. `report.txt` says how many maps were left out and their size.

The rules are in `rules.json` next to the exe (version 5); each list is explained at its top. `report.txt` shows,
per rule, how many packages it dropped with an example, and lists the data classes no rule names yet. Packages of an
unlisted class are kept.

Navigation data checked against PC builds: 6.20's `Deimos_Gameplay` (CL-4497486) is, apart from `AthenaNavMesh-Fiend`
(51,211 tiles) and its root component, the same in both: the same 657 exports with the same properties (the level's
actor list aside, which holds the navmesh), the 11 brush `BodySetup`s' cooked PhysX data byte for byte the same, and
no lighting data, PhysX serializer, texture or bulk data in either. Save the World levels with a built navmesh match
the PC copies (6.20's `Zone_Arid_TheGhostTown` is byte for byte the same; the 2.5, 5.21 and 6.00 navmeshes have the
same sizes), so keeping them changes nothing, apart from the few with console lighting or PhysX data inside, which
`report.txt` and the release notes name.

### Options

Run `ServerAssetsExtractor --help` for all of them. The useful ones:

| Option | What it does |
| --- | --- |
| `--out <folder>` | Where the files go: an empty or new folder, never inside the build |
| `--dry-run` | Only list and count. With `--out`, it writes `contents.txt` and `report.txt` but no pak |
| `--ue 4.19`, `--ue 4.20`, `--ue 4.21`, `--ue 4.22`, `--ue 4.23` or `--ue 4.24` | The engine version, if it can't tell: 4.19 for 1.7.2 to 2.4.2, 4.20 for 2.5 to 4.x, 4.21 for 5.x, 6.x and 7.00, 4.22 for 7.10 to 8.00, 4.23 for 8.20 to 10.40, 4.24 for 11.00 to 11.50 |
| `--aes <hex>` | The AES key |
| `--cl <changelist>` | The changelist, if it can't find it (it names the files) |
| `--include <prefix>`, `--exclude <prefix>` | Only, or not, pak paths starting with this, e.g. `FortniteGame/Content/` |
| `--max-size <size>` | Leave out any package bigger than this, e.g. `200MB` |
| `--include-maps` | Keep every map (they are left out by default, except levels with a built navmesh and the `keepLevelPaths` levels); platform-cooked levels without a navmesh still go |
| `--max-map-size <size>` | Leave out levels bigger than this, unless they hold a navmesh |
| `--rules <file>` | Use another rules file |
| `verify <pak>` | Check a pak: version 3, mount point `../../../`, entries and hashes, that CUE4Parse reads it, that it holds nothing the rules leave out (no platform-cooked export, no bulk data, no level outside `keepLevelPaths` unless `--allow-maps`, a level with a built navmesh excepted), its `.sig` and `contents.txt`. It fails a pak from an extractor before 3.0.0 |
| `filter <pak>` | Copy a pak with only what the current rules keep, with a new sig, `contents.txt` and `report.txt` (default `filtered/<name>.pak` next to it), then `verify` it. For bringing a pak made with older rules up to date without the console build. It only keeps what the pak holds: a 3.0.0 pak has no navmesh levels to bring back |
| `container <pak> --game <PC build> --out <folder>` | For a build whose PC version loads packages from IoStore containers (`.ucas`/`.utoc`, 14.40 on) and none from a pak: write the pak's packages as an unsigned container, with a pak of its other files beside it. It refuses a damaged pak, and warns about imports the PC build lacks and packages that import each other. `--package <name>` (`*` allowed) or `--list <file>` (one package path per line) takes only some. Given one or more containers' `.utoc` of one build instead of a pak, it copies the packages named, if the rules keep them, unchanged but for their ids and the mark that keeps server-only objects out of a client. `--replace <folder>` takes changed copies of some of them in their place, for a build whose classes have other members than the container's own: container packages as they are in the `.ucas`, uncompressed, each named after its path with `~` for `/`. `--name` gives the files another name than the input's |

For a submission, use the defaults: no `--include`, `--exclude`, size limits or edited rules.

### Adding assets to a published pak

If someone finds that one more map or data package is needed, the pak doesn't have to be extracted again.
A contributor attaches (or links, for big files) the loose `.uasset`, `.uexp`, `.umap` and `.ubulk` files on a
["Server assets pak" issue](https://github.com/PongooDev/Core-ServerAssets/issues/new/choose), in a folder laid out
like the game (`FortniteGame/Content/...`), which is what FModel's **Export Raw Data** produces from the console
build. A maintainer then runs:

```
ServerAssetsExtractor add <existing.pak> <files or folders...> [--out new.pak] [--force] [--ue 4.20]
```

- Folder arguments give each file's pak path from the folder structure. A single file can be passed as
  `<file>=FortniteGame/Content/...` (or sit inside a `FortniteGame/` folder).
- The result is a new pak with the same format and `../../../` mount point (default `added/<name>.pak` next to the
  old pak, never the old pak itself). A path that is already in the pak is replaced; others are added. The `.sig` is
  rebuilt, `contents.txt` is written beside the new pak, and `verify` runs at the end.
- Paths outside `FortniteGame/` and `Engine/` are refused.
- Anything the default rules leave out (UI, textures and the like) gets a warning and is not added, unless `--force`
  is given. Maps are never refused for being maps, so a map can be added this way. A platform-cooked package (a
  texture, mesh, material, audio, lighting data, bulk data) still fails the final `verify` with `--force`, so such a
  pak can't be published.
- Then the maintainer republishes the pak (new size and SHA-256 in `manifest.json`).

### Troubleshooting

- **"no .pak files were found"**: point it at the folder that holds `FortniteGame`, or at `FortniteGame\Content\Paks`.
  An unpacked console build often has its paks a few folders down; the extractor looks up to six levels deep.
- **"The AES key ... doesn't open these paks"** or **"no AES key opened them"**: the key is for another version. Use
  the key of the PC build of exactly the same version, or set that PC build up in FModel first.
- **"Not mounted: ..."** for some paks: those need a key the extractor doesn't know (a dynamic key). FModel's
  dynamic keys for the build are used when it has them; otherwise those paks' files are left out.
- **"No pak could be mounted"**, or most packages unreadable in `report.txt`: the engine version is wrong. Pass
  `--ue 4.19`, `--ue 4.20`, `--ue 4.21`, `--ue 4.22` or `--ue 4.23`.
- **"... of the kept packages are in IoStore containers, whose packages can't go in a pak"**: the build (14.40 on) keeps
  its packages in `.ucas`/`.utoc` files. The extractor can list such a build with `--dry-run`, not make a pak of it.
- **The final check shows FAIL**: don't submit the pak. Open an issue with `report.txt` instead. "packages are ones
  the rules leave out" means the pak has platform-cooked or other left-out content: it was made with an older
  extractor or edited rules. Make it again with the current extractor and its own `rules.json`.
- **Windows warns about the exe**: choose More info, then Run anyway. It isn't signed.

### Building it (developers)

The source is in [`tools/ServerAssetsExtractor`](tools/ServerAssetsExtractor). It needs the .NET 10 SDK and uses
[CUE4Parse](https://github.com/FabianFG/CUE4Parse), pinned in the `.csproj`.

- Run from source: `dotnet run -c Release --project tools/ServerAssetsExtractor -- <build folder> --dry-run`
- Release exe: `dotnet publish tools/ServerAssetsExtractor -c Release -r win-x64 -o <folder>` makes one
  self-contained `ServerAssetsExtractor.exe`, with `rules.json` beside it (the exe also carries a built-in copy).
- Tests: `dotnet test tools/ServerAssetsExtractor.Tests` (builds a small pak in a temp folder; no game build needed).

## Contributing a pak

1. Make the pak with [the extractor](#making-a-pak-with-the-extractor), **version 3.1.0 or later** and its own
   `rules.json`, from a console build of the **same version and changelist** as a PC build Core supports. Check the
   changelist it prints; it reads the build's `Engine/Build/Build.version` when there is one. Its check at the end
   must pass: a pak with any texture, mesh, material, audio, lighting or other console-cooked data fails it, outside
   a level kept for its built navmesh.
2. Test it if you can: put the pak and sig in a PC build's `FortniteGame\Content\Paks` and host a server. The
   server log says when Core uses a real asset instead of its stand-in.
3. Share the `.pak` and `.sig`. GitHub issues only take attachments up to 25 MB, so a pak (hundreds of MB) can't be
   attached there, zipped or not. **Preferred: a release on your own fork**, which the maintainer can download
   straight away:
   1. [Fork this repository](https://github.com/PongooDev/Core-ServerAssets/fork) (the **Fork** button, top right).
   2. On your fork, open **Releases** (right-hand column of the repository page), then **Draft a new release**.
   3. Under **Choose a tag**, type a new tag, such as `cl-<changelist>`, and choose **Create new tag**. The tag
      name doesn't matter.
   4. Drag the `.pak` and `.sig` into the **Attach binaries** box and wait for the uploads to finish. GitHub allows
      up to 2 GB per file. Don't zip them.
   5. Click **Publish release**. It has to be published, not saved as a draft, or nobody else can download it.
   6. Copy the release's page link for the issue.

   **Fallback:** a host with direct downloads, such as [pixeldrain.com](https://pixeldrain.com) or a Dropbox link
   (set it to "anyone with the link can view"). gofile and MEGA block automated downloads, so the maintainer has to
   download those by hand, and publishing may take longer.
4. [Open a "Server assets pak" issue](https://github.com/PongooDev/Core-ServerAssets/issues/new?template=server_assets_pak.yml)
   with the release link (or links), the extractor's version, and `contents.txt` and `report.txt` attached (those
   two are small). Once the pak is published as a release here, you can delete your fork's release or upload.

**What gets checked before a pak is published:**
- it is for the right changelist
- it was made by the extractor (3.1.0 or later) with its default rules: `verify` passes, including its check that the
  pak holds nothing the rules leave out, and `contents.txt` matches
- it loads on a headless server

If you only have [FModel](https://fmodel.app) JSON exports, not a pak, share them on
[CoreV2's "Server asset data" form](https://github.com/PongooDev/CoreV2/issues/new?template=server_asset_data.yml).
Core can use the data to make its stand-ins match Epic's.

## manifest.json

```json
{
  "schema": 2,
  "builds": {
    "3901517": {
      "version": "3.0",
      "pak": "ServerAssets-3.0-CL-3901517.pak",
      "url": "https://github.com/PongooDev/Core-ServerAssets/releases/download/cl-3901517/ServerAssets-3.0-CL-3901517.pak",
      "sha256": "<64 lowercase hex digits>",
      "size": 1234567,
      "sig": {
        "file": "ServerAssets-3.0-CL-3901517.sig",
        "url": "https://github.com/PongooDev/Core-ServerAssets/releases/download/cl-3901517/ServerAssets-3.0-CL-3901517.sig",
        "sha256": "<64 lowercase hex digits>",
        "size": 80
      },
      "contents": [
        "/Game/Athena/Maps/Athena_LocationVolumes"
      ]
    }
  }
}
```

| Field | Meaning |
| --- | --- |
| `schema` | The format version. `2` since `sig` was added, and a manifest with any `sig` must be `2`. Launchers before 1.0.15 only read schema `1`, so they install nothing rather than a pak without its sig. The launcher ignores a manifest with a schema it doesn't know |
| `builds` | One entry per build. The key is the build's changelist, as digits only |
| `version` | The Fortnite version, for people reading the file |
| `pak` | The release asset's file name |
| `url` | Where to download it. It must be a release download in this repository (`https://github.com/PongooDev/Core-ServerAssets/releases/download/...`) |
| `sha256` | The pak's SHA-256, in hex. The launcher only installs a pak whose hash matches |
| `size` | The pak's size in bytes. The launcher checks it too |
| `sig` | Optional. The pak's signature file, for builds that sign their paks (their own paks have `.sig` files next to them). It has `file` (the release asset's file name, ending in `.sig`), `url`, `sha256` and `size`, with the same rules as the pak's. The launcher installs it next to the pak as `pakchunkCoreServerAssets-<platform>_P.sig`, and installs and removes both together. Leave it out for builds that don't sign their paks, and no sig is installed |
| `contents` | The asset paths in the pak |

The launcher refuses the whole manifest if any entry is incomplete or points outside this repository's releases.

## containers.json

From 14.40 the game looks packages up in IoStore containers (`.utoc` and `.ucas`) only, so those builds get a container
beside a pak that is almost empty. They are listed in a file of their own, because older launchers would install the
pak without its container. It has the format of `manifest.json` with `"schema": 1`, and every entry also has `utoc` and
`ucas`, each with `file`, `url`, `sha256` and `size` as `sig` has. `contents` leaves out the prefab and prop records (15.00's container has nothing else, so its entry lists the prefabs). The launcher installs
and removes all four files together.

## Publishing a pak (maintainer)

Fetch the pak from the issue first: a fork's release link downloads directly (`gh release download <tag> --repo <fork>`),
as does a pixeldrain or Dropbox link, while gofile and MEGA links have to be downloaded by hand. Once a contributed pak
has passed the checks (`ServerAssetsExtractor verify <pak>` checks its format, that it holds nothing the rules leave
out, its sig and `contents.txt`). A pak made with an extractor before 3.0.0 fails `verify`; run
`ServerAssetsExtractor filter <pak>` on it, which keeps only what the current rules keep and writes a new sig, and
publish that one. A pak made with 3.0.0 passes `verify` but lacks the levels with a built navmesh, which `filter`
can't add back: ask for one made with 3.1.0, or `filter` the contributor's 2.0.0 pak if there is one. Even a trusted
contributor's pak goes through `verify`, and through `filter` when it fails:

1. Name it `ServerAssets-<version>-CL-<changelist>.pak`, and its sig, if it has one, `ServerAssets-<version>-CL-<changelist>.sig`.
2. Create a release tagged `cl-<changelist>`, titled `<version> (CL-<changelist>)`, and upload the pak (and sig) to
   it. List the assets it contains in the release notes, and link the issue it came from.
3. Get the hash and size of each file: `(Get-FileHash <file> -Algorithm SHA256).Hash.ToLower()` and
   `(Get-Item <file>).Length`.
4. Add its entry to `manifest.json`: version, pak, the release asset's download URL, sha256, size and contents (the
   lines of the extractor's `contents.txt`), plus
   `sig` for a build that signs its paks. Check it parses: in a Core-Launcher checkout, build the tests and run
   `Core.Launcher.Tests.exe -method Core.Launcher.Tests.ServerAssetsTests.ParsesTheRealManifest` with
   `CORE_SERVER_ASSETS_MANIFEST` set to the file's path. Commit it to `main`.

Hosts' launchers install the pak the next time they start a server for that build.

To replace a pak, upload the new file to the same release under the same name (`gh release upload cl-<changelist>
<pak> <sig> --clobber`), update the entry's `url`, `sha256` and `size`, and its sig's, because a sig only fits the
pak it was made for, and add a note to the release saying what changed. Launchers compare the installed copy's
SHA-256 with the manifest's and replace it. To withdraw a pak, remove its entry, and launchers remove the installed
copy.

On 2026-11-12 every published full extraction was replaced this way: rebuilt with `filter` under rules version 3,
which took out `AthenaCurveAtlas01` (a console-format texture, Season 5 and 6), the levels with console lighting or
PhysX data, and the Save the World levels kept only for their navmeshes. Each release's notes list what went.
Later that night they were rebuilt again, with 3.1.0's `filter` (rules version 4) run on the contributors' original
paks, which brought back every level with a built navmesh, `Deimos_Gameplay` included. The console texture and the
levels whose navmesh has no tiles stay out. The release notes say which levels came back.

Game files never go in this repository's git history. They are only release assets, so the manifest and the
contribution forms can live on even if a release is taken down.

## ❤️ Support Core

Core is an open-source ecosystem consisting of multiple interconnected projects.

If you find Core useful or appreciate the work that goes into its development, consider supporting the project through GitHub Sponsors.

Your contributions help support the continued development and maintenance of the entire Core ecosystem, including:

- Core gameserver development.
- Backend infrastructure and services.
- Core Launcher development.
- Server assets and related infrastructure.
- Bug fixes, improvements and future development.

All contributions are voluntary. Sponsorship does not provide exclusive functionality, paid features or additional access.

**Support Core:** https://github.com/sponsors/PongooDev

Thank you for supporting Core! ❤️

### Credits:
- Andrew (andr1ww_) for discovering xbox builds have serverassets.
- MrWallio and 90sNath for getting the server assets
- MrPodge6 for making sigs for the paks
- a friend of MrPodge6 for the 14.50 container
