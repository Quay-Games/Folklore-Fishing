[System.Serializable]
public class TutorialInstance
{
    public bool isCompleted = false;
    public NodeGraphDataContainer nodeGraph;
    public SceneName sceneToLoad;
    public bool needsLoading = false;
}