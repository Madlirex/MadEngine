using MadEngine.Core;

namespace MadEngine;

public class FolderAsset : Asset
{
    protected override string DefaultExtension { get; set; } = "";
    protected override string DefaultName { get; set; } = "NewFolder";
}