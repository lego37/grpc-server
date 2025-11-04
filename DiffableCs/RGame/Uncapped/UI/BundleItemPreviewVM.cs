namespace Uncapped.UI;

public class BundleItemPreviewVM : ViewModel<BundleItemPreviewModel>, IInjectMenuDependencies
{
	[SerializeField]
	private RewardItemVM _rewardItemVM; //Field offset: 0x58
	[SerializeField]
	private UIGameFeatureUnlockVM _gameFeatureUnlockVM; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private bool _isSelected; //Field offset: 0x70
	private uint _amount; //Field offset: 0x74
	private bool _isGameFeature; //Field offset: 0x78

	public uint Amount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public bool IsGameFeature
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public bool IsSelected
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public BundleItemPreviewVM() { }

	private void ClearItemPreviewModels() { }

	public uint get_Amount() { }

	public bool get_IsGameFeature() { }

	public bool get_IsSelected() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnItemSelected() { }

	protected virtual void RefreshViewModel() { }

	public void set_Amount(uint value) { }

	public void set_IsGameFeature(bool value) { }

	public void set_IsSelected(bool value) { }

}

