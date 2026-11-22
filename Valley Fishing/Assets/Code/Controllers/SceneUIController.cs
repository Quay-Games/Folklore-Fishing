using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SceneUIController : MonoBehaviour
{
    public List<GameUIItem> uiItems = new List<GameUIItem>();

    [ContextMenu("Register UI to Controller")]
    public void RegisterAllUIItemsInScene()
    {
        var scene = gameObject.scene;
        if (!scene.IsValid() || !scene.isLoaded)
            return;

        uiItems.Clear();

        foreach (var root in scene.GetRootGameObjects())
        {
            var itemsByObject = root.GetComponentsInChildren<GameUIItem>(true)
                .Where(item => item != null)
                .GroupBy(item => item.gameObject);

            foreach (var items in itemsByObject)
            {
                foreach (var item in items)
                {
                    var itemType = item.GetType();
                    bool hasMoreDerivedComponent = items.Any(
                        other => other.GetType().IsSubclassOf(itemType));

                    if (!hasMoreDerivedComponent)
                        uiItems.Add(item);
                }
            }
        }
    }
    //the two methods below should allow the UI Manager to stay up to date with all the UI Items in a scene

    public void Start()
    {
        UIManager.Instance.RegisterAllUIItems(uiItems);
    }

    private void OnDestroy()
    {
        UIManager.Instance.DeregisterAllUIItems(uiItems);
    }
}
