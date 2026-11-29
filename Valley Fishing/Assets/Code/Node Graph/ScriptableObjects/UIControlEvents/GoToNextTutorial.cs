using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(menuName = "UIControl/Go To Next Tutorial")]

public class GoToNextTutorial : UIControlEvent
{
    public override bool ActionInstead()
    {
        ProgressionManager.Instance.progressTutorial();
        return false;
    }
}