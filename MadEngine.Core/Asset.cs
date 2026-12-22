namespace MadEngine.Core;

public abstract class Asset : MadObject
{
    [DoNotSave] private bool _initialized;
    
    public override string DefaultName => "NewAsset";
    [DoNotSave] public string AbsolutePath => Path.Combine(FullDir, $"{Name}{Extension}");
    [DoNotSave] public string RelativePath => Path.GetRelativePath(Application.Directory, AbsolutePath);
    
    [DoNotSave] public virtual string DefaultExtension => ".asset";
    [DoNotSave] private string? _extension;
    [DoNotSave] public string Extension
    {
        get => _extension ??= DefaultExtension;
        set => RegisterChange(() => _extension = value);
    }
    
    [DoNotSave] public string FullDir
    {
        get => _fullDir;
        set => RegisterChange(() => _fullDir = value);
    }
    [DoNotSave] private string _fullDir = Application.AssetsPath;
    [DoNotSave] public string RelativeDir => Path.GetRelativePath(Application.Directory, FullDir);

    public Asset() : base(false) 
    {
        if(SuppressRegistration) return;
        AssetRegistry.Register(this);
        _initialized = true;
    }

    public Asset(bool autoRegister) : base(autoRegister)
    {
        if (autoRegister) _initialized = true;
    }

    ~Asset()
    {
        Dispose(false);
    }

    protected override void OnDispose(bool disposing)
    {
        if (disposing)
        {
            AssetRegistry.UnregisterAsset(this);
        }
        base.OnDispose(disposing);
    }
}