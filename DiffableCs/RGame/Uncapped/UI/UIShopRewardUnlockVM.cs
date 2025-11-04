namespace Uncapped.UI;

public class UIShopRewardUnlockVM : ViewModel<UIShopRewardUnlockModel>, IInjectMenuDependencies
{
	[SerializeField]
	private CosmeticItemVM _cosmeticItemVM; //Field offset: 0x58
	private string _titleText; //Field offset: 0x60
	private bool _showSeasonProgress; //Field offset: 0x68
	private string _seasonProgressCounter; //Field offset: 0x70
	private bool _showPackageRemaining; //Field offset: 0x78
	private string _packageRemainingText; //Field offset: 0x80
	private bool _showEquipButton; //Field offset: 0x88
	private bool _showContinueButton; //Field offset: 0x89
	private bool _showSkipButton; //Field offset: 0x8A
	private IUIObjectPool _pool; //Field offset: 0x90
	private SignalRouter _signalRouter; //Field offset: 0x98

	public private string PackageRemainingText
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private string SeasonProgressCounter
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private bool ShowContinueButton
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowEquipButton
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowPackageRemaining
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool ShowSeasonProgress
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool ShowSkipButton
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private string TitleText
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public UIShopRewardUnlockVM() { }

	public string get_PackageRemainingText() { }

	public string get_SeasonProgressCounter() { }

	public bool get_ShowContinueButton() { }

	public bool get_ShowEquipButton() { }

	public bool get_ShowPackageRemaining() { }

	public bool get_ShowSeasonProgress() { }

	public bool get_ShowSkipButton() { }

	public string get_TitleText() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinueButtonClicked() { }

	public void OnEquipButtonClicked() { }

	public void OnSkipButtonClicked() { }

	protected virtual void RefreshViewModel() { }

	private void set_PackageRemainingText(string value) { }

	private void set_SeasonProgressCounter(string value) { }

	private void set_ShowContinueButton(bool value) { }

	private void set_ShowEquipButton(bool value) { }

	private void set_ShowPackageRemaining(bool value) { }

	private void set_ShowSeasonProgress(bool value) { }

	private void set_ShowSkipButton(bool value) { }

	private void set_TitleText(string value) { }

}

