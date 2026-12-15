using UnrealProspero.Build.Sdk;
using AutomationTool;
using UnrealBuildTool;

namespace UnrealProspero.Automation;

public abstract partial class UnrealProsperoPlatform : Platform
{
    private readonly Target target;

    protected UnrealProsperoPlatform(UnrealTargetPlatform platform, Target target) : base(platform)
    {
        this.target = target;
    }

    protected override string GetPlatformExeExtension() => target == Target.Windows ? ".exe" : target == Target.Ps5 ? ".elf" : "";
}

public sealed class AdkPS5Platform : UnrealProsperoPlatform
{
    public AdkPS5Platform() : base(UnrealTargetPlatform.AdkPS5, Target.Ps5) { }
}
