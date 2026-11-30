# AirframeAPI - Funny title here

AirframeAPI has one primary job, which is to sync mod lists and do everything in its power to prevent desyncing vanilla players.
AirframeAPI also has a handful of additional features for developers

# Features

- Simple Mod list sync
- Robust Vanilla desync prevention
- Extensions for dealing with Il2Cpp arrays and lists.

# Developer must knows

This section contains must know info every mod developer should know about, I strongly recommend reading it in full.

## Using AirframeAPI

Referencing AirframeAPI is essentially the same process for referencing the vanilla dependencies.
My preferred way of dependency management is something like this, in my csproj.

```xml
  <ItemGroup>
    <Reference Include="$(ProjectDir)/.lib/*.dll" Private="false" />
  </ItemGroup>
```

And then I just create a folder called .lib, and stuff any libraries I might need

## Registration

Content

## The Fail Safe

Content
