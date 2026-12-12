using UnityEngine;
using System.Collections;

public class DisableInputActionData : BaseData
{
    public Container_Enum<InputActionType> ActionType = new Container_Enum<InputActionType>("Action");
    public Container_Bool DisableEnable = new Container_Bool("Enable/Disable");
    public override IEnumerator Run()
    {
        switch(ActionType.Value)
        {
            case InputActionType.SKIP:
                GameManager.Instance.InputController.skipAllowed = DisableEnable.Value;
                Debug.Log($"Skip Input is now {(DisableEnable.Value ? "Enabled" : "Disabled")}");
                break;
        }
        yield return null;
    }
}