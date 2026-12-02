using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;

[System.Serializable]
public class GiveItemIfNotHadData : BaseData
{
    public Container_EnumSelect<ItemCategory> ChosenItem = new Container_EnumSelect<ItemCategory>(new List<Type> { typeof(FishName), typeof(BaitName), typeof(BaitName) }, newLabel: "Item Category");
    public Container_Int amount = new Container_Int("Amount");

    public override IEnumerator Run()
    {
        switch (ChosenItem.listCategory)
        {
            case ItemCategory.Fish:
                FishName fishName = (FishName)ChosenItem.Value;
                InventoryManager.Instance.SetFishIfNotHad(fishName, amount.Value);
                break;
            case ItemCategory.Bait:
                BaitName baitName = (BaitName)ChosenItem.Value;
                InventoryManager.Instance.SetBaitIfNotHad(baitName, amount.Value);
                break;
        }
        yield break;
    }
}