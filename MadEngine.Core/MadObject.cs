namespace MadEngine.Core;

/// <summary>
/// Base class for all engine objects.
/// </summary>
public abstract class MadObject : IDisposable
{
    [DoNotSave] private bool _initialized;
    
    /// <summary>
    /// Name of the MadObject instance.
    /// </summary>
    public string Name
    {
        get => NameInternal;
        set
        {
            if(_initialized) AssetRegistry.Unregister(this);
            NameInternal = value;
            if(_initialized) AssetRegistry.Register(this);
        }
    }

    protected virtual string NameInternal { get; set; } = "NewObject";
    
    /// <summary>
    /// Unique ID of the MadObject instance.
    /// </summary>
    public Guid Guid { get => _guid; set => SetGuid(value); }
    private Guid _guid = Guid.NewGuid();

    [DoNotSave] protected bool Disposed { get; private set; }
    [DoNotSave] public static bool SuppressRegistration { get; set; } = false;

    public MadObject()
    {
        if (SuppressRegistration) return;
        AssetRegistry.Register(this);
        _initialized = true;
    }
    
    public MadObject(bool autoRegister)
    {
        if (!autoRegister) return;
        AssetRegistry.Register(this);
        _initialized = true;
    }

    public void EndInit()
    {
        if (_initialized) return;
        AssetRegistry.Register(this);
        _initialized = true;
    }
    
    ~MadObject()
    {
        Dispose(false);
    }

    public void Destroy()
    {
        Dispose();
    }
    
    public void SetGuid(Guid guid)
    {
        if(_initialized) AssetRegistry.Unregister(this);
        _guid = guid;
        if(_initialized) AssetRegistry.Register(this); 
    }

    public override string ToString()
    {
        return $"{Name}##{Guid}";
    }

    protected virtual void OnDispose(bool disposing) {}
    
    protected void Dispose(bool disposing)
    {
        if (Disposed) return;

        if (disposing)
        {
            AssetRegistry.Unregister(this);
        }
        
        OnDispose(disposing);
        Disposed = true;
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}