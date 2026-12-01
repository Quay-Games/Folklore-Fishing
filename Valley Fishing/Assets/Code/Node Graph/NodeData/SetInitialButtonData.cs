using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class SetInitialButtonData : BaseData
{
    public Container_Enum<UIType> buttonToLink = new Container_Enum<UIType>("Button");

    public override IEnumerator Run()
    {
        try
        {
            var currentButton = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            var button = UIManager.Instance.GetUIItemByType(buttonToLink.Value);
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }
        catch
        {
            Debug.LogError("A non button was requested to be linked to the current button");
        }
        yield return null;
    }
}
