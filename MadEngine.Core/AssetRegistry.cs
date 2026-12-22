namespace MadEngine.Core;

public static class AssetRegistry
{
    public static Asset[] Assets => [.. _assets.Values];

    public static IReadOnlyDictionary<string, Guid> GuidByPath => _guidByPath;
    private static Dictionary<string, Guid> _guidByPath = new();

    public static IReadOnlyDictionary<Guid, string> PathByGuid => _pathByGuid;

    private static Dictionary<Guid, string> _pathByGuid = new();
    
    public static IReadOnlyDictionary<Guid, Asset> AssetsByGuid => _assets;
    private static Dictionary<Guid, Asset> _assets = new();

    public static IReadOnlyDictionary<Type, List<Asset>> AssetRegistries => _assetRegistries;
    private static Dictionary<Type, List<Asset>> _assetRegistries = new();

    public static IReadOnlyDictionary<Guid, MadObject> ObjectMap => _objectMap;
    private static Dictionary<Guid, MadObject> _objectMap = new();

    public static void Register(MadObject obj)
    {
        if (_objectMap.TryGetValue(obj.Guid, out var existing) && ReferenceEquals(existing, obj))
            return;
        
        RegisterObject(obj);
        if(obj is Asset asset) RegisterAsset(asset);
    }

    public static void Unregister(MadObject obj)
    {
        UnregisterObject(obj);
        if(obj is Asset asset) UnregisterAsset(asset);
    }
    
    public static void RegisterAsset(Asset asset)
    {
        GetUniquePath(asset);
        
        if (_assets.ContainsKey(asset.Guid))
        {
            Console.WriteLine($"[Warning] Duplicate GUID {asset.Guid} found for asset '{asset.AbsolutePath}'. Regenerating a fresh runtime GUID.");
            asset.SetGuid(Guid.NewGuid());
        }
        
        if (_guidByPath.ContainsKey(asset.AbsolutePath))
        {
            Console.WriteLine($"[Error] Path collision skipped: {asset.AbsolutePath}");
            return;
        }
        
        _guidByPath.Add(asset.AbsolutePath, asset.Guid);
        _pathByGuid.Add(asset.Guid, asset.AbsolutePath);
        _assets.Add(asset.Guid, asset);

        if (!_assetRegistries.TryGetValue(asset.GetType(), out List<Asset>? value))
        {
            value = [];
            _assetRegistries[asset.GetType()] = value;
        }

        value.Add(asset);
    }

    public static void UnregisterAsset(Asset asset)
    {
        string path = asset.AbsolutePath;
        _guidByPath.Remove(path);
        _pathByGuid.Remove(asset.Guid);
        _assets.Remove(asset.Guid);

        if (!_assetRegistries.ContainsKey(asset.GetType())) return;
        _assetRegistries[asset.GetType()].Remove(asset);
        if (_assetRegistries[asset.GetType()].Count == 0) _assetRegistries.Remove(asset.GetType());
    }

    public static void GetUniquePath(Asset asset)
    {
        if (!_guidByPath.ContainsKey(asset.AbsolutePath))
            return;

        int i = 1;
        string newPath = Path.Combine(asset.FullDir, $"{asset.Name}_{i}{asset.Extension}");
        
        while (_guidByPath.ContainsKey(newPath))
        {
            i++;
            newPath = Path.Combine(asset.FullDir, $"{asset.Name}_{i}{asset.Extension}");
        }

        asset.SetName(asset.Name + "_" + i);
    }

    public static void RegisterObject(MadObject obj)
    {
        if (_objectMap.ContainsKey(obj.Guid))
        {
            Console.WriteLine($"[Warning] Duplicate GUID {obj.Guid} found for object {obj.Name}'. Regenerating a fresh runtime GUID.");
            obj.SetGuid(Guid.NewGuid()); 
        }   
        _objectMap.Add(obj.Guid, obj);
    }

    public static void UnregisterObject(MadObject obj)
    {
        _objectMap.Remove(obj.Guid);
    }

    public static MadObject? GetObject(Guid guid)
    {
        return _objectMap.GetValueOrDefault(guid);
    }
    
    public static Asset? GetAsset(Guid guid)
    {
        return _assets.GetValueOrDefault(guid);
    }
    
    public static Guid? GetGuid(string path)
    {
        return _guidByPath.GetValueOrDefault(path);
    }

    public static string? GetPath(Guid guid)
    {
        return _pathByGuid.GetValueOrDefault(guid);
    }

    public static MadObject[] GetObjectsImplementing(Type type)
    {
        return [.. _objectMap.Values.Where(type.IsInstanceOfType)];
    }

    public static Asset[] GetAssetsImplementing(Type type)
    {
        return [.. _assets.Values.Where(type.IsInstanceOfType)];
    }
    
    public static void Clear()
    {
        foreach (var pair in _objectMap.ToArray())
        {
            pair.Value.Destroy();
        }
        _objectMap.Clear();
        _pathByGuid.Clear();
        _guidByPath.Clear();
        _assets.Clear();
        _assetRegistries.Clear();
    }
}