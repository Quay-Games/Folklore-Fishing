using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using UnityEngine;

[CreateAssetMenu(menuName = "ListenEvent/Listen for Inventory Size")]
public class ListForInventoryOfSize : ListenEvent
{
    [SerializeField] public ItemCategory chosenInventory;
    [SerializeField] public int inventorySize;
    private bool satisfied = false;
    [SerializeReference] private List<OwnedItemTypeData> listToCheck;

    public override IEnumerator StartListening()
    {
        satisfied = false;
        listToCheck = GetCorrectInventory() ;
        yield return Run();
    }

    public void CheckStock()
    {
        satisfied = Utilities.GetTotalItemsInInventoryCollection(GetCorrectInventory()) >= inventorySize;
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
                return GameManager.Instance.ShopController.BaitShop.ShopStock.ShopStock;
        }
        return null;
    }
}