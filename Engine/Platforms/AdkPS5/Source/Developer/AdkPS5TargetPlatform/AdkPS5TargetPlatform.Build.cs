using UnrealBuildTool;

public class AdkPS5TargetPlatform : ModuleRules
{
    public AdkPS5TargetPlatform(ReadOnlyTargetRules target) : base(target)
    {
        CppStandard = CppStandardVersion.Cpp20;
        bEnableExceptions = true;
        PrivateDependencyModuleNames.AddRange(new[] { "Core", "TargetPlatform", "UnrealProsperoTargetPlatformCommon" });
    }
}
