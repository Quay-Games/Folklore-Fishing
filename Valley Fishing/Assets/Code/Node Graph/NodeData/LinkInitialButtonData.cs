using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class LinkInitialButtonData : BaseData
{
    public Container_Enum<UIType> buttonToLink = new Container_Enum<UIType>("Button to link to");
    public Container_Enum<UIDirection> direction = new Container_Enum<UIDirection>("In direction");

    public override IEnumerator Run()
    {
        try {
            var currentButton = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
            var button = UIManager.Instance.GetUIItemByType(buttonToLink.Value).GetComponent<Button>();
            Navigation newNav = currentButton.navigation;
            switch(direction.Value)
            {
                case UIDirection.Left:
                    newNav.selectOnLeft = button;
                    break;
                case UIDirection.Right:
                    newNav.selectOnRight = button;
                    break;
                case UIDirection.Up:
                    newNav.selectOnUp = button;
                    break;
                case UIDirection.Down:
                    newNav.selectOnDown = button;
                    break;
            }
            currentButton.navigation = newNav;
        } catch
        {
            Debug.LogError("A non button was requested to be linked to the current button");
        }
        yield return null;
    }
}
