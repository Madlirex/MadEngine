namespace MadEngine.Core;

public abstract class MadObject : IDisposable
{
    [DoNotSave] private bool _initialized;
    
    public virtual string DefaultName => "NewMadObject";
    private string? _name;
    public string Name
    {
        get => _name ??= DefaultName;
        set => RegisterChange(() => _name = value);
    }

    private Guid _guid = Guid.NewGuid();
    public Guid Guid 
    { 
        get => _guid; 
        set => RegisterChange(() => _guid = value); 
    }

    [DoNotSave] protected bool Disposed { get; private set; }
    [DoNotSave] public static bool SuppressRegistration { get; set; }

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

    public virtual void EndInit()
    {
        if (_initialized) return;
        AssetRegistry.Register(this);
        _initialized = true;
    }

    protected void RegisterChange(Action action)
    {
        if (!_initialized || Disposed)
        {
            action.Invoke();
            return;
        }
        
        AssetRegistry.Unregister(this);
        action.Invoke();
        AssetRegistry.Register(this);
    }

    internal void SetGuid(Guid guid)
    {
        _guid = guid;
    }

    internal void SetName(string name)
    {
        _name = name;
    }
    
    ~MadObject()
    {
        Dispose(false);
    }

    public void Destroy()
    {
        OnDestroy();
        Dispose();
    }

    public override string ToString()
    {
        return $"{Name}##{Guid}";
    }

    protected virtual void OnDestroy() {}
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