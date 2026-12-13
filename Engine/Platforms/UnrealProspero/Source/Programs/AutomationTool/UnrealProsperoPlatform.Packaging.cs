using System;
using System.IO;
using System.Linq;
using System.Threading;
using UnrealProspero.Build.Packaging;
using UnrealProspero.Build.Sdk;
using AutomationTool;
using EpicGames.Core;
using UnrealBuildTool;

namespace UnrealProspero.Automation;

public abstract partial class UnrealProsperoPlatform
{
    public override void Package(ProjectParams parameters, DeploymentContext context, int workingChangelist)
    {
        SdkInstallation.RequireDirectory(context.StageDirectory.FullName);
        if (context.StageTargets.Count == 0) throw new AutomationException("No UnrealProspero build receipts to package");
        foreach (StageTarget stage in context.StageTargets)
        {
            if (stage.Receipt.Platform != TargetPlatformType) throw new AutomationException("Receipt platform does not match packaging platform");
            UnrealProsperoReceipt.Read(stage.Receipt.AdditionalProperties).ValidateTarget(target);
        }
        if (target != Target.Ps5)
        {
            foreach (StageTarget stage in context.StageTargets)
            {
                BuildProduct[] products = stage.Receipt.BuildProducts.Where(product => product.Type == BuildProductType.Executable).ToArray();
                if (products.Length == 0) throw new AutomationException("No executable in UnrealProspero receipt");
                foreach (BuildProduct product in products)
                {
                    string executable = SdkInstallation.RequireFile(Path.Combine(context.StageDirectory.FullName, context.GetStagedFileLocation(product.Path).Name));
                    SdkInstallation.RequireDirectory(Path.Combine(Path.GetDirectoryName(executable)!, "libs"));
                }
            }
            return;
        }
        string commandLine = Path.Combine(context.StageDirectory.FullName, "UECommandLine.txt");
        if (!File.Exists(commandLine) || string.IsNullOrWhiteSpace(File.ReadAllText(commandLine))) throw new AutomationException("A PS5 image requires a staged UECommandLine.txt");
        if (context.StageTargets.Count != 1) throw new AutomationException("A PS5 image requires exactly one target receipt");
        TargetReceipt receipt = context.StageTargets[0].Receipt;
        BuildProduct[] executables = receipt.BuildProducts.Where(product => product.Type == BuildProductType.Executable).ToArray();
        if (executables.Length != 1) throw new AutomationException("A PS5 image requires exactly one executable");
        SdkInstallation sdk = UnrealProsperoReceipt.Read(receipt.AdditionalProperties);
        string metadata = Path.Combine(parameters.RawProjectPath.Directory.FullName, "Build/UnrealProspero");
        string work = Path.Combine(parameters.RawProjectPath.Directory.FullName, "Intermediate/UnrealProspero/Packaging", Guid.NewGuid().ToString("N"));
        string app0 = Path.Combine(work, "app0");
        string stagedElf = SdkInstallation.RequireFile(Path.Combine(context.StageDirectory.FullName, context.GetStagedFileLocation(executables[0].Path).Name));
        foreach (string file in Directory.EnumerateFiles(context.StageDirectory.FullName, "*", SearchOption.AllDirectories))
        {
            if (new FileReference(file) == new FileReference(stagedElf)) continue;
            string destination = Path.Combine(app0, Path.GetRelativePath(context.StageDirectory.FullName, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        string image = Path.Combine(work, "application." + Ps5Package.ReadFormat(metadata));
        Ps5Package package = new(metadata, stagedElf, app0, image, Path.Combine(work, "package"));
        package.BuildAsync(sdk, CancellationToken.None).GetAwaiter().GetResult();
        File.Move(image, context.StageDirectory.FullName + "." + package.Format, true);
    }

    public override void GetFilesToArchive(ProjectParams parameters, DeploymentContext context)
    {
        if (target != Target.Ps5)
        {
            base.GetFilesToArchive(parameters, context);
            return;
        }
        string metadata = Path.Combine(parameters.RawProjectPath.Directory.FullName, "Build/UnrealProspero");
        string image = SdkInstallation.RequireFile(context.StageDirectory.FullName + "." + Ps5Package.ReadFormat(metadata));
        context.ArchiveFiles(Path.GetDirectoryName(image)!, Path.GetFileName(image), false);
    }
}
