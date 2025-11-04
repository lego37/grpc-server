namespace Uncapped.UI;

public class PostGameRewardItemVM : ViewModel<PostGameRewardItemModel>
{
	[SerializeField]
	private RewardItemVM _rewardItem; //Field offset: 0x58
	private bool _collected; //Field offset: 0x60
	private bool _locked; //Field offset: 0x61
	private string _toolTip; //Field offset: 0x68

	public private bool Collected
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool Locked
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private string RewardToolTip
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public PostGameRewardItemVM() { }

	public bool get_Collected() { }

	public bool get_Locked() { }

	public string get_RewardToolTip() { }

	protected virtual void RefreshViewModel() { }

	private void set_Collected(bool value) { }

	private void set_Locked(bool value) { }

	private void set_RewardToolTip(string value) { }

}

