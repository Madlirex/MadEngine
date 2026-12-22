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
        _activeScene = scene;
    }

    public static void LoadScene(int index)
    {
        if (Scenes.Count == 0) Scenes.Add(new Scene());
        _activeScene = Scenes[index];
    }
}