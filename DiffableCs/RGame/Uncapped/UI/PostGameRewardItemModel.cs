namespace Uncapped.UI;

public class PostGameRewardItemModel
{
	public IntKey<Entitlement> RewardIntKey; //Field offset: 0x10
	public bool Collected; //Field offset: 0x14
	public bool Locked; //Field offset: 0x15
	public string ToolTip; //Field offset: 0x18
	public string RewardText; //Field offset: 0x20

	public PostGameRewardItemModel() { }

}

