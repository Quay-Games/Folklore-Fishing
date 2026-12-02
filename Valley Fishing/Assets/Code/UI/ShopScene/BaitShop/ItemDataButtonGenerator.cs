using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public abstract class ItemDataButtonGenerator : GameUIItem

{
    #region Enums

    enum ListUsed
    {
        Fish,
        Bait,
        Inventions
    }

	enum NavigationType {
		Horizontal,
		Vertical
	}

    #endregion


    #region Serialized Fields

    [SerializeField] private ItemDataButton itemButton;
    [SerializeField] private GameObject buttonParent;
    [SerializeField] private Button initialButton;
    [SerializeField] private Button leaveShopButton;
    [SerializeField] private ListUsed listUsed = ListUsed.Fish;
	[SerializeField] private NavigationType navigationType;

	#endregion


	#region Properties
	protected List<OwnedItemTypeData> Items { get; set; }
	[field:SerializeField]private List<ItemDataButton> ItemDataButtons = new List<ItemDataButton>();
   [field:SerializeField] private List<Button> Buttons = new List<Button>();
    private bool Initialized { get; set; }

    #endregion


    #region Mono Behaviours

    public new void OnEnable()
    {
		base.OnEnable();
        List<OwnedItemTypeData> chosenList;
		UIType buttonType;
        switch(listUsed)
        {
            case ListUsed.Fish:
                chosenList = InventoryManager.Instance.OwnedFishTypeDatas;
				buttonType = UIType.BaitshopFish;
                break;
            case ListUsed.Bait:
				//this if statement is actually an important distinction
				if (GameManager.Instance.ShopController != null) {
					//this is the list of the bait shop's bait, and is used in the shop
					chosenList = GameManager.Instance.ShopController.BaitShop.ShopStock.Inventory;
                    buttonType = UIType.BaitshopBait;
                }
                else {
					//this is the list of the player's bait, and is used in the level
					chosenList = InventoryManager.Instance.OwnedBaitTypeDatas;
					buttonType = UIType.LevelBaitSelect;
				}
                break;
			case ListUsed.Inventions:
				chosenList = InventionManager.Instance.CraftableInventions;
				buttonType = UIType.InventorsItem;
				break;
			default:
                chosenList = InventoryManager.Instance.OwnedFishTypeDatas;
                buttonType = UIType.BaitshopFish;
                break;
        }

		//assign the list so we can use it later
        Items = chosenList;

        List<bool> buttonsToEnable = new List<bool>();
		if (this.initialButton != null) {
			if (!this.Initialized) {
				this.Buttons.Add(initialButton);
			}
			buttonsToEnable.Insert(0, true);
		}
		for (int i = 0; i < chosenList.Count; i++) {
			if (chosenList[i].quantity > 0 ||
				listUsed == ListUsed.Inventions) {
				buttonsToEnable.Add(true);
			}
			else {
				buttonsToEnable.Add(false);
			}
		}
		for (int i = 0; i < chosenList.Count; i++) {
			ItemDataButton buttonInstance;
			if (this.ItemDataButtons.Count <= i) {
				buttonInstance = Instantiate(itemButton, buttonParent.transform);
				buttonInstance.name = chosenList[i].OwnedItemData.ItemName;
				this.ItemDataButtons.Add(buttonInstance);
				this.Buttons.Add(buttonInstance.Button);
			}
			else {
				buttonInstance = this.ItemDataButtons[i];
				this.ItemDataButtons[i]= buttonInstance;
				this.Buttons[i] = buttonInstance.Button;
			}
			//here is where we assign the button types to the buttons, needed for the UI types of nodes
			buttonInstance.buttonType = buttonType;
            buttonInstance.AssignData(chosenList[i]);				
		}
		Utilities.DisableUnusedButtons(buttonsToEnable, this.Buttons);
		if (navigationType == NavigationType.Horizontal) {
			Utilities.LinkHorizontalButtons(this.Buttons, leaveShopButton);
		}
		else {
			Utilities.LinkVerticalButtons(this.Buttons, leaveShopButton);
		}
        if (leaveShopButton != null) {
            leaveShopButton.transform.SetAsLastSibling();
			Buttons.Add(leaveShopButton);
		}
        this.Initialized = true;        
        for (int i = 0; i < this.Buttons.Count; i++)
        {
            if (this.Buttons[i].gameObject.activeSelf)
            {
                this.Buttons[i].gameObject.AddComponent<SelectButtonUtility>();
                return;
            }
        }
    }

    #endregion

}
