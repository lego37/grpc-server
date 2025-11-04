namespace Uncapped.UI;

public class DailyRewardItemVM : ViewModel<DailyLoginRewardItemRuntime>
{
	[SerializeField]
	private RewardItemVM _rewardVM; //Field offset: 0x58
	private uint _dayCount; //Field offset: 0x60
	private bool _isClaimed; //Field offset: 0x64
	private bool _isJustAcquired; //Field offset: 0x65
	private IntKey<CosmeticSlotLabel> _cosmeticType; //Field offset: 0x68
	private LocalizedString _cosmeticName; //Field offset: 0x70
	private bool _isPending; //Field offset: 0x78

	public LocalizedString CosmeticName
	{
		 get { } //Length: 5
		 set { } //Length: 125
	}

	public IntKey<CosmeticSlotLabel> CosmeticType
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public uint DayCount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public bool IsClaimed
	{
		 get { } //Length: 5
		 set { } //Length: 208
	}

	public bool IsJustAcquired
	{
		 get { } //Length: 5
		 set { } //Length: 208
	}

	public bool IsPending
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public bool IsPreviouslyClaimed
	{
		 get { } //Length: 17
	}

	public DailyRewardItemVM() { }

	private static DailyLoginRewardItemRuntime CreateMockModel(IMenuDependenciesProvider menuDependencies) { }

	public LocalizedString get_CosmeticName() { }

	public IntKey<CosmeticSlotLabel> get_CosmeticType() { }

	public uint get_DayCount() { }

	public bool get_IsClaimed() { }

	public bool get_IsJustAcquired() { }

	public bool get_IsPending() { }

	public bool get_IsPreviouslyClaimed() { }

	protected virtual void RefreshViewModel() { }

	public void set_CosmeticName(LocalizedString value) { }

	public void set_CosmeticType(IntKey<CosmeticSlotLabel> value) { }

	public void set_DayCount(uint value) { }

	public void set_IsClaimed(bool value) { }

	public void set_IsJustAcquired(bool value) { }

	public void set_IsPending(bool value) { }

}

