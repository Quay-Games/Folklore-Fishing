using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(menuName = "UIControl/Go To Next Tutorial")]

public class GoToNextTutorial : UIControlEvent
{
    public override bool ActionInstead()
    {
        ProgressionManager.Instance.progressTutorial();
        //we are letting end nodes handle this now
        return false;
    }
}