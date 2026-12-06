using FMODUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;


[System.Serializable]
public class NPCDialogueData : BaseData {
    public Container_EventReference VoiceEvent = new Container_EventReference();
    public Container_Bool ProgressGraph = new Container_Bool("Progress Immediately");
    //public Container_Bool PriorityLine = new Container_Bool("Priority Line");
    public DialogueTextData DialogueText;
    public override IEnumerator Run()
    {
        bool finished = false;

        void OnFinished(bool skipped)
        {
            finished = true;
        }

        AudioManager.Instance.OnVoiceLineOver += OnFinished;

        try
        {
            if(VoiceEvent.Value.IsNull)
            {
                Debug.LogWarning("No voice event assigned to this dialogue node.");
                ProgressGraph.Value = true; //skip this node if no voice event is assigned
            }
            else
            {
                //if(PriorityLine.Value)
                //{
                    AudioManager.Instance.PlayPriorityVoiceOver(VoiceEvent.Value);
                //}
                //else
                //{
                //    AudioManager.Instance.PlayVoiceOver(VoiceEvent.Value);
                //}
            }
            DialogueTextData tmp = DialogueText;

            //Only wait if we say to wait
            if(!ProgressGraph.Value)
            {
                while (!finished)
                {
                    yield return null;
                }
            }
        }
        finally
        {
            AudioManager.Instance.OnVoiceLineOver -= OnFinished;
        }
    }

}


[System.Serializable]
public class NPCDialogueData_BaseContainer {
	public Container_Int ID = new Container_Int();
}

[System.Serializable]
public class DialogueTextData : NPCDialogueData_BaseContainer {
	public Container_String GuidID = new Container_String();
	public List<LanguageGeneric<string>> Text = new List<LanguageGeneric<string>>();
}
