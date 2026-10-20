namespace Uncapped.UI;

public class UIShopRewardUnlockModel
{
	public string TitleText; //Field offset: 0x10
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x18
	public bool ShowSeasonProgres; //Field offset: 0x1C
	public uint SeasonProgressMax; //Field offset: 0x20
	public uint SeasonProgressCurrent; //Field offset: 0x24
	public uint PackagesRemaining; //Field offset: 0x28
	public bool ShowEquip; //Field offset: 0x2C
	public bool ShowContinue; //Field offset: 0x2D
	public bool ShowSkip; //Field offset: 0x2E

	public UIShopRewardUnlockModel() { }

}

