using System;
using UnrealProspero.Build.Sdk;

namespace UnrealBuildTool;

public partial struct UnrealTargetPlatform
{
    public static UnrealTargetPlatform AdkPS5 { get; } = FindOrAddByName("AdkPS5");
}

public partial struct UnrealPlatformGroup
{
    public static UnrealPlatformGroup UnrealProspero { get; } = FindOrAddByName("UnrealProspero");
}

internal static class UnrealProsperoPlatformNames
{
    public static Target GetTarget(UnrealTargetPlatform platform)
    {
        if (platform == UnrealTargetPlatform.AdkPS5) return Target.Ps5;
        throw new ArgumentOutOfRangeException(nameof(platform), platform, "Not an UnrealProspero platform");
    }
}
