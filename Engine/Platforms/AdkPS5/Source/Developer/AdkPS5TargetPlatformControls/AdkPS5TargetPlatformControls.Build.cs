using UnrealBuildTool;

public class AdkPS5TargetPlatformControls : ModuleRules
{
    public AdkPS5TargetPlatformControls(ReadOnlyTargetRules target) : base(target)
    {
        CppStandard = CppStandardVersion.Cpp20;
        bEnableExceptions = true;
        PrivateDependencyModuleNames.AddRange(new[] { "Core", "DesktopPlatform", "TargetPlatform", "UnrealProsperoTargetPlatformCommon", "AdkPS5TargetPlatformSettings" });
        if (target.bCompileAgainstEngine) PrivateDependencyModuleNames.Add("Engine");
    }
}
