using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "ListenEvent/Listen For Bite")]
public class ListenForBite : ListenEvent
{
    private bool hasBitten = false;
    public override IEnumerator StartListening()
    {
        hasBitten = false;
        GameManager.Instance.LevelController.OnFishBit += Satisfy;
        yield return CheckBite();
    }

    private IEnumerator CheckBite()
    {
        while (!hasBitten)
        {
            yield return null;
        }
        GameManager.Instance.LevelController.OnFishBit -= Satisfy;
    }

    private void Satisfy()
    {
        hasBitten = true;
    }
}