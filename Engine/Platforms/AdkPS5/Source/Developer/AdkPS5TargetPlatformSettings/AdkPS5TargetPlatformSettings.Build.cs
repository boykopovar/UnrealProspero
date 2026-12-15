using UnrealBuildTool;

public class AdkPS5TargetPlatformSettings : ModuleRules
{
    public AdkPS5TargetPlatformSettings(ReadOnlyTargetRules target) : base(target)
    {
        CppStandard = CppStandardVersion.Cpp20;
        bEnableExceptions = true;
        PrivateDependencyModuleNames.AddRange(new[] { "Core", "TargetPlatform", "UnrealProsperoTargetPlatformCommon" });
        if (target.bCompileAgainstEngine) PrivateDependencyModuleNames.Add("Engine");
    }
}
