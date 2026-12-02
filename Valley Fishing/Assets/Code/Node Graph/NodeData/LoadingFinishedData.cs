using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LoadingFinishedData : BaseData
{

    public override IEnumerator Run()
    {
        ProgressionManager.Instance.FinishLoad();
        yield break;
    }
}
