using MadEngine.Core.AssetManagement;

namespace MadEngine.Core.SceneManagement;

public static class SceneManager
{
    public static Scene ActiveScene
    {
        get
        {
            if(_activeScene == null)
                LoadScene(0);
            return _activeScene!;
        }
    }

    private static Scene? _activeScene;
    public static List<Scene> Scenes = [];

    public static void LoadScene(Scene scene)
    {
        EngineCommandsManager.Enqueue(new LoadSceneCommand(scene));
    }

    public static void LoadScene(int index)
    {
        if (Scenes.Count == 0) Scenes.Add(new Scene());
        LoadScene(Scenes[index]);
    }

    public static void LoadSceneUnsafe(Scene scene)
    {
        if (_activeScene != null) UnloadScene(_activeScene);
        _activeScene = scene;
        var importer = ImporterRegistry.GetImporter(typeof(Scene)) as SceneImporter;
        importer?.Load(scene.AbsolutePath);
    }

    public static void LoadSceneUnsafe(int index)
    {
        if (Scenes.Count == 0) Scenes.Add(new Scene());
        LoadSceneUnsafe(Scenes[index]);
    }
    
    public static void UnloadScene(Scene scene)
    {
        scene.ClearUnsafe();
    }
}