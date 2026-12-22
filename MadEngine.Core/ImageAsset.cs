namespace MadEngine.Core;

public class ImageAsset : Asset
{
    protected override string DefaultName { get; set; } = "NewImage";
    [DoNotSave] public string Path => AbsolutePath;
}