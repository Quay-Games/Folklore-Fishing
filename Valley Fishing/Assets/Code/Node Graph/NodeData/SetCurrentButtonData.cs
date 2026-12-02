using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class SetCurrentButtonData : BaseData
{
    public Container_Enum<UIType> buttonToLink = new Container_Enum<UIType>("Button");

    public override IEnumerator Run()
    {
        try
        {
            var button = UIManager.Instance.GetUIItemByType(buttonToLink.Value);
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
        catch
        {
            Debug.LogError("Failure to set current button");
        }
        yield return null;
    }
}
