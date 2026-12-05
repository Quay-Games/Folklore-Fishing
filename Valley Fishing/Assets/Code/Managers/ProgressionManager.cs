using Project.DialogueEditor;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgressionManager : Singleton<ProgressionManager>
{
	[field:SerializeField] public int LocationsUnlocked { get; set; } = 1;
	[SerializeField] public List<TutorialInstance> tutorialsCompleted;
	[SerializeField] public BaitShopStock firstShopTutorialStock;
	[SerializeField] public BaitShopStock secondShopTutorialStock;
	[SerializeField] public bool inTutorial;
	[SerializeField] public bool loading;

    public void Start()
    {
		if(inTutorial)
		{
            loadNodeGraph(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());
			//loading = FindFirstIncompleteTutorial().needsLoading;
        }
        SceneManager.activeSceneChanged += loadNodeGraph;
    }

	public void FinishLoad()
	{
		loading = false;
	}

    public BaitShopStock GetCurrentBaitShopStock()
	{
		if (!tutorialsCompleted[1].isCompleted)
		{
			return firstShopTutorialStock;
		}
		else
		{
			return secondShopTutorialStock;
		}
	}

	public SceneName GetSceneNeededByLatestTutorial()
	{
        return FindFirstIncompleteTutorial().sceneToLoad;
    }

	public void progressTutorial()
	{
		CompleteLatestTutorial();
		if(FindFirstIncompleteTutorial() == null)
		{
			return;
		}
		//either load a new scene so the progression manager can load the graph there or load the next graph
		if((int)FindFirstIncompleteTutorial().sceneToLoad != SceneManager.GetActiveScene().buildIndex)
		{
			//tell the loading screen to turn on if it needs to
			loading = FindFirstIncompleteTutorial().needsLoading;
			Debug.Log(SceneManager.GetActiveScene().buildIndex);
			if (SceneManager.GetActiveScene().buildIndex == (int)SceneName.CalvinLevel) {
				Debug.Log("here");
				loading = true;
			}
			SceneManager.LoadScene((int)GetSceneNeededByLatestTutorial());
		} else
		{
            loadNodeGraph(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());
        }
    }

	public void CompleteLatestTutorial()
	{
        TutorialInstance firstUncompleteTutorial = FindFirstIncompleteTutorial();
        firstUncompleteTutorial.isCompleted = true;
    }

	public void wipeProgressAndRestart()
	{
        foreach (TutorialInstance tutorial in tutorialsCompleted)
        {
            tutorial.isCompleted = false;
        }
        inTutorial = true;
        SceneManager.LoadScene((int)GetSceneNeededByLatestTutorial());
    }

	private TutorialInstance FindFirstIncompleteTutorial()
	{
		return tutorialsCompleted.Find((item) => { return item.isCompleted == false; });
    }

	private void loadNodeGraph(Scene oldScene, Scene newScene)
	{
		//dont load node graphs if we arent in tutorial mode
        if (newScene.buildIndex == (int)GetSceneNeededByLatestTutorial() && inTutorial)
        {
            TutorialInstance firstUncompleteTutorial = tutorialsCompleted.Find((item) => { return item.isCompleted == false; });
			NodeGraphManager.Instance.LoadNewNodeGraph(firstUncompleteTutorial.nodeGraph);
        }
    }


}
