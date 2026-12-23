namespace MadEngine.Core;

public abstract class Component : MadObject
{
    public string ComponentType => GetType().AssemblyQualifiedName!;
    public Component()
    {
        Name = "NewComponent";
    }
    
    public GameObject GameObject => _gameObject;
    private GameObject _gameObject;
    
    internal void AssignGameObject(GameObject gameObject)
    {
        OnGameObjectAssign(gameObject);
        _gameObject = gameObject;
    }

    protected virtual void OnGameObjectAssign(GameObject gameObject) {}

    public virtual void Awake() {}
    public virtual void Start() {}
    public virtual void Update(float deltaTime) {}
    
    public virtual void EditorStart() {}
    public virtual void EditorUpdate(float deltaTime) {}

    public override string ToString()
    {
        return $"{Name}##{GameObject.Guid}/{Guid}";
    }
}
