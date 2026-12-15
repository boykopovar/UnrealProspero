using Microsoft.Extensions.Logging;

namespace UnrealBuildTool;

internal abstract class UnrealProsperoPlatformFactory : UEBuildPlatformFactory
{
    public override void RegisterBuildPlatforms(ILogger logger)
    {
        UEBuildPlatform.RegisterBuildPlatform(new UnrealProsperoPlatform(TargetPlatform, UnrealProsperoSettings.Load(), logger), logger);
        UEBuildPlatform.RegisterPlatformWithGroup(TargetPlatform, UnrealPlatformGroup.UnrealProspero);
    }
}

internal sealed class AdkPS5PlatformFactory : UnrealProsperoPlatformFactory
{
    public override UnrealTargetPlatform TargetPlatform => UnrealTargetPlatform.AdkPS5;
}
