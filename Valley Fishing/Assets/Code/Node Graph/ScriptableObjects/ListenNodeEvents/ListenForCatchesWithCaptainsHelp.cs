using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "ListenEvent/Listen for Catches with Captain's Help")]
public class ListenForCatchesWithCaptainsHelp : ListenEvent
{
    [SerializeField] private int numCatches;
    private int numCaughtToDate = 0;

    public override IEnumerator StartListening()
    {
        GameManager.Instance.LevelController.OnFishCaught += IncrementCatches;
        numCaughtToDate = 0;
        yield return CheckNumCatches();
    }

    private IEnumerator CheckNumCatches()
    {
        while (numCaughtToDate < numCatches)
        {
            yield return null;
        }
        GameManager.Instance.LevelController.OnFishCaught -= IncrementCatches;
    }

    private void IncrementCatches()
    {
        numCaughtToDate++;
    }
}