using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelStateData : BaseData
{
    public Container_Enum<LevelController.State> LevelStateValues = new Container_Enum<LevelController.State>("Level State");

    public override IEnumerator Run()
    {
        switch (LevelStateValues.Value)
        {
            //this is the only case that needs to be handled specially atm
            case LevelController.State.ReelingFish:
                AudioManager.Instance.PlayReelSound(FMODManager.Instance.ReelSound);
                GameManager.Instance.LevelController.ForceSetState(LevelController.State.ReelingFish);
                break;
            default:
                GameManager.Instance.LevelController.ForceSetState(LevelStateValues.Value);
                break;
        }
        yield break;
    }
}
