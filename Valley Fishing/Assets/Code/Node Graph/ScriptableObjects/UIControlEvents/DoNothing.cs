using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(menuName = "UIControl/Do Nothing")]

public class DoNothing : UIControlEvent
{
    public override bool ActionInstead()
    {
        return false;
    }
}