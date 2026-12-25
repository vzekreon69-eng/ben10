# Ben 10 Mira Mod

## How it plays
- Ben is a normal Impostor until his first kill.
- That kill unlocks XLR8 (faster). The second unlocks Four Arms (longer kill reach).
- Transforming lasts 15s, then has a 20s cooldown. Press the Omnitrix again to change back early.
- Crewmates see a plain coloured crewmate with the alien's name.
- Each alien can kill once per game. The normal kill button is blocked while transformed.
- Meetings and death end the transformation.

## Build (needs the .NET SDK and internet)
From the folder that holds MiraAPI.sln:

    dotnet build Ben10MiraMod/Ben10MiraMod.csproj -c Release

Copy `Ben10MiraMod.dll` and `MiraAPI.dll` into `Among Us/BepInEx/plugins`.
BepInEx (IL2CPP) and Reactor must be installed, and every player needs the same files.

## Status
Not yet compiled or tested in game.

## Adding your own art
Put a transparent PNG, facing right, about 150 x 180 pixels, in `Ben10MiraMod/Resources/Aliens/`:
`xlr8.png` or `fourarms.png` (lowercase). Then build again.
Without a PNG the coloured placeholder is used. Size and height are set at the top of `Visuals/AlienSprite.cs`.
