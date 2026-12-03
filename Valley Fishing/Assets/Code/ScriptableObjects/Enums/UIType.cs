using UnityEngine;

public enum UIType{
	//Level
	LEVEL,
	LevelBaitSelect,
	LevelCatchUI,
	DemoEndScreen,
	SlowReelTutorial,
	MidReelTutorial,
	FastReelTutorial,
	Rain,

	//Shore	
	SHORE,
	BaitShop,
	RodShop,
	Icthyologists,
	Inventors,
	BackToBoat,

	//BaitShop

	BAITSHOP,
	BaitshopFishBasket,
	BaitshopFish,
	BaitshopFishBoard,
	BaitshopBait,
	BaitshopBaitBoard,
	BaitshopLeaveShop,
    BaitshopFishBoardButton,
    BaitshopBaitBoardButton,

    //RodShop
    RODSHOP,
   RodshopReelSpeed,
   RodshopStrafeSpeed,
   RodshopFailSpeed,
   RodshopLeaveShop,

	//Icthyologist
	ICTHYOLOGIST,
	IchthyologistEntry,

	//Inventorys
	INVENTORS,
	InventorsItem,

	//Locations
	LocationRiver,
	LocationSwamp,
	LocationSea,
	LocationLavaPool,
	//Utility
	GENERATED,
	DEFAULT,
	//MORE LEVEL (Put here to not ruin the indicies of already chosen enums)
	DemoPlayAgain,
	DemoWishList,
	DemoQuit

}
