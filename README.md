<div align="center">

<img src="Images/Sillystrap.png" width="128" alt="Sillystrap crescent and stars" />

# Sillystrap

![][badge-license]
![][badge-actions]
![][badge-downloads]
[![][badge-latest]][repo-latest]
![][badge-stars]

</div>

Sillystrap is a custom launcher for Roblox and Roblox Studio based on
[Fishstrap][fishstrap] and [Bloxstrap][bloxstrap]. It follows your Windows light
or dark theme and uses a violet palette inspired by the [Silicate logo][logo].

Download `Sillystrap.exe` from [GitHub Releases][repo-latest]. If you find a bug,
[open an issue][repo-new-issue].

> [!NOTE]
> Sillystrap runs on **Windows 10 and above.** For other operating
> systems, such as Mac OS and various Linux distributions, you can try
> [AppleBlox][appleblox] and [Sober][sober] respectively.

## First launch

Open `Sillystrap.exe` while connected to the internet. Sillystrap installs to
`%LOCALAPPDATA%\Sillystrap`, adds desktop and Start menu shortcuts, registers
Roblox links, then installs and opens the Global Roblox Player. There is no
setup wizard. Run `Sillystrap.exe -nolaunch` to install without opening Roblox.

Sillystrap downloads and verifies missing Microsoft runtimes (.NET 6 Desktop
x64 and WebView2), unless you previously declined WebView2. On Windows N it
also installs the Media Feature Pack through Windows Update. Windows may ask
for administrator approval. If a restart is required, restart Windows and open
Sillystrap again.

To publish the single EXE from source, use the pinned .NET SDK and the Visual C++
x64 build tools with the Windows SDK. Cross-compiling requires
`x86_64-w64-mingw32-g++` and `x86_64-w64-mingw32-windres`. Users do not need
these build tools.

## Features

- Detailed server information using [RoValra][rovalra]'s API
- Support for Roblox Studio
- Unhidden FastFlags editor
  - You cannot apply FastFlags not present in the allowlist. This does not
    affect Roblox Studio. [Learn more][devforum-fflags]
- Global Basic Settings editor
  - Ability to increase frame rate cap, toggle quality levels and more
- Game invites and shareable join links
- Cache cleaner, channel switcher and many more

## Special thanks

- [Valra](https://github.com/NotValra) for providing their API
- Other independent contributors

<div align="center">

![][repo-showcase-light]
![][repo-showcase-dark]

</div>

[badge-license]:   https://img.shields.io/github/license/hnrie/fishstrap?style=flat-square
[badge-actions]:   https://img.shields.io/github/actions/workflow/status/hnrie/fishstrap/ci-release.yml?branch=main&style=flat-square&label=builds
[badge-downloads]: https://img.shields.io/github/downloads/hnrie/fishstrap/latest/total?style=flat-square&color=9996ff
[badge-latest]:    https://img.shields.io/github/v/release/hnrie/fishstrap?style=flat-square&color=554fc2
[badge-stars]:     https://img.shields.io/github/stars/hnrie/fishstrap?style=flat-square&color=8581ee

[repo-latest]:    https://github.com/hnrie/fishstrap/releases/latest
[repo-new-issue]: https://github.com/hnrie/fishstrap/issues/new/choose

[repo-showcase-dark]:  Images/Showcase-Dark.png#gh-dark-mode-only
[repo-showcase-light]:  Images/Showcase-Light.png#gh-light-mode-only

[logo]:      https://getsilicate.xyz/logo.png
[fishstrap]: https://github.com/fishstrap/fishstrap
[bloxstrap]: https://bloxstraplabs.com
[appleblox]: https://github.com/AppleBlox/appleblox
[sober]:     https://sober.vinegarhq.org
[rovalra]:   https://www.rovalra.com

[devforum-fflags]: https://devforum.roblox.com/t/allowlist-for-local-client-configuration-via-fast-flags/3966569
