using System.Collections;

public class ProgressTutorialData : BaseData
{
    public override IEnumerator Run()
    {
        ProgressionManager.Instance.progressTutorial();
        yield return null;
    }
}