using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;

[CreateAssetMenu(menuName = "ListenEvent/Listen for Inventory Size")]
public class ListForInventoryOfSize : ListenEvent
{
    private enum GTLT
    {
        GreaterThanOrEqualTo,
        LessThanOrEqualTo
    }
    [SerializeField] public ItemCategory chosenInventory;
    [SerializeField] private GTLT greaterThanOrLessThan;
    [SerializeField] public int inventorySize;
    private bool satisfied = false;
    private List<OwnedItemTypeData> listToCheck;

    public override IEnumerator StartListening()
    {
        satisfied = false;
        listToCheck = GetCorrectInventory() ;
        yield return Run();
    }

    public void CheckStock()
    {
        Debug.Log("Listening checkstock");
        if(greaterThanOrLessThan == GTLT.GreaterThanOrEqualTo)
        {
            satisfied = Utilities.GetTotalItemsInInventoryCollection(listToCheck) >= inventorySize;
        } else
        {
            satisfied = Utilities.GetTotalItemsInInventoryCollection(listToCheck) <= inventorySize;
        }
    }

    private IEnumerator Run()
    {
        while (!satisfied)
        {
            CheckStock();
            yield return null;
        }
    }

    private List<OwnedItemTypeData> GetCorrectInventory()
    {
        switch (chosenInventory)
        {
            case (ItemCategory.Fish):
                return InventoryManager.Instance.OwnedFishTypeDatas;
            case (ItemCategory.Bait):
                return InventoryManager.Instance.OwnedBaitTypeDatas;
            case (ItemCategory.BaitShopBait):
                return GameManager.Instance.ShopController.BaitShop.ShopStock.Inventory;
        }
        return null;
    }
}