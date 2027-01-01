# MyPipes

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MyPipes/
- Original author(s): Oren Chapo @ Team MediaPortal
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MyPipes puzzle game plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/MyPipes-0.1.2.0.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*. The package installs only `Pipes.dll`.

## Skins

The package no longer bundles `%Skin%` layouts. The maintained MediaPortal 1.39 skin packages
own `myPipes.xml` and the `Media\Pipes` assets.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild Pipes/Pipes.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* 0.1.0.3: replaced legacy Blue3 `font16` with `TitanLight16` in the Titan skin XML
* 0.1.2.0: removed the bundled per-skin layouts/media (`Skins/` tree, 824 `%Skin%` entries); the maintained skins ship `myPipes.xml`
* window 426144 opens and renders the 3x2 pipe board, tile cursor, level/moves/score panel in the MediaPortal 1.39 Titan test client
* package passes release preflight and portable client smoke test

Origin and licence: see `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MyPipes, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MyPipes - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MyPipes - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MyPipes - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MyPipes - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
