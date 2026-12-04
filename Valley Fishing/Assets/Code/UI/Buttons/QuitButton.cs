using UnityEngine;

public class QuitButton : ButtonVoiceOverComponent
{
    public override bool ButtonClicked(bool buttonInteractable)
    {
        if (!base.ButtonClicked(buttonInteractable))
        {
            return false;
        }
        Application.Quit();
        return false;
    }

}
