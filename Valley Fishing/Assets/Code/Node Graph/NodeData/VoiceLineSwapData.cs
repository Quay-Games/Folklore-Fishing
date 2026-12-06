using FMODUnity;
using System.Collections;

public class VoiceLineSwapData : BaseData
{
    public Container_EventReference LineToListenFor = new Container_EventReference("Swap");
    public Container_EventReference LineToSubstitute = new Container_EventReference("With");
    public Container_Bool ProgressGraph = new Container_Bool("Progress when line stars");

    private bool satisfied = false;
    private bool lineFinished = false;

    public override IEnumerator Run()
    {
        lineFinished = false;
        satisfied = false;

        void OnLineFinished(bool skipped)
        {
            lineFinished = true;
        }

        AudioManager.Instance.PlayLineInstead = DecideToPlayVoiceLineInstead;

        while (!satisfied)
        {
            yield return null;
        }

        AudioManager.Instance.PlayLineInstead = null;

        AudioManager.Instance.OnVoiceLineOver += OnLineFinished;
        AudioManager.Instance.PlayPriorityVoiceOver(LineToSubstitute.Value);
        if(!ProgressGraph.Value)
        {
            while (!lineFinished)
            {
                yield return null;
            }
        }
        AudioManager.Instance.OnVoiceLineOver -= OnLineFinished;
        yield return null;
    }

    public bool DecideToPlayVoiceLineInstead(EventReference lineAboutToPlay)
    {
        if(lineAboutToPlay.Equals(LineToListenFor.Value))
        {
            satisfied = true;
        }
        return satisfied;
    }
}