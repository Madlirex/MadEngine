namespace MadEngine.Core;

public class ImageAsset : Asset
{
    public override string DefaultName => "NewImage";
    [DoNotSave] public string Path => AbsolutePath;
}