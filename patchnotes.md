[h1]v0.1.22[/h1]
- card images now render with the higher resolution portrait image
- fix for baselib update

[h1]v0.1.21[/h1]
- fix for latest beta

[h1]v0.1.20[/h1]
- fix for latest beta exporting limitless upgrade cards infinite times

[h1]v0.1.19[/h1]
- fix

[h1]v0.1.18[/h1]
- Fixed a bug where having a workshop version and a non-workshop version of the same mod would prevent you from exporting
- Attempted to fix file paths being incorrect on macos

[h1]v0.1.17[/h1]
- Fixed incompatibility with the newest beta

[h1]v0.1.16[/h1]
- Fixed a crash where the exporter would try to export mods that weren't loaded

# v0.1.15
- Fixed bug with new baselib version

# v0.1.14
- Fixed bug with new baselib version

# v0.1.13
- Fixed a bug preventing exports with new game version

# v0.1.12
- Fixed an issue where some modded keywords would not export

# v0.1.11
- Fixed a crash related to a BaseLib update
- Make phantasmal gardener and tough egg export dummy images for now instead of failing

# v0.1.10
- Fixed a bug where the exporter would try to create dynamic variables using the wrong constructor

# v0.1.9
- Star costs are now strings
- Fixed bug with exporter not running on the new game version
- Fixed x-star-cost cards not exporting their star cost
- Made mad science export

# v0.1.8
- Fix all card pools that had the colourless energy icon (e.g. curse) being tagged as colourless rather than themself

# v0.1.7
- Fix modded energy icons not being substituted properly

# v0.1.6
- Make card color values consistent with relic & potion pool values
- Make potion rarity field's name consistent with StS1's exporter's

# v0.1.5
- All orbs (including glass and modded orbs) now export

# v0.1.4
- Set window size to 1080p on run, for consistent image sizes

# v0.1.3
- Keyword support

# v0.1.2
- Creature images now render (a number of them are broken)
- Relics now report which ancient they're from
- Added wiki data templates for cards and potions
- Images for relic hovertips are now rendered

# v0.1.1
- Fixed Scriban dependency not loading on windows