namespace Doozy.Runtime.UIManager;

public class UIButtonId : CategoryNameId
{
	internal enum BattlePassScreen
	{
		PurchaseLevelsDialog = 0,
		ShopSubscription = 1,
	}

	internal enum Concede
	{
		Accept = 0,
		Decline = 1,
	}

	internal enum CosmeticMainScreen
	{
		Announcer = 0,
		ArmyPaint = 1,
		CoreSkin = 2,
		Emotes = 3,
		ExpansionSkin = 4,
		Fatality = 5,
		ProfileAvatar = 6,
		ProfileBanner = 7,
		Spray = 8,
		WorkerSkin = 9,
	}

	internal enum Game
	{
		ShowConcede = 0,
		ShowOptions = 1,
		ShowOptionsMenu = 2,
	}

	internal enum MainMenu
	{
		Back = 0,
		BattlePassScreen = 1,
		CosmeticScreen = 2,
		CustomGameScreen = 3,
		FriendsListScreen = 4,
		LoadoutScreen = 5,
		OptionMenu = 6,
		PlayMainScreen = 7,
		ProfileScreen = 8,
		ShopScreen = 9,
		UncappedTVScreen = 10,
	}

	internal enum ShopScreen
	{
		FeatureBundle = 0,
		OtherBundle = 1,
		ShopDeal = 2,
		Subscription = 3,
	}


	public UIButtonId() { }

	public UIButtonId(string category, string name, bool custom = false) { }

}

