namespace Uncapped;

public class EntitlementUnlockSourceVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	protected ServiceManager _serviceManager; //Field offset: 0x58
	private IMenuFlowController _menuFlowController; //Field offset: 0x60
	private IUIObjectPool _uiObjectPool; //Field offset: 0x68
	private bool _steamConnected; //Field offset: 0x70
	private EntitlementUnlockSource _unlockSource; //Field offset: 0x74
	private bool _showHardCurrencyPrice; //Field offset: 0x78
	private bool _showSoftCurrencyPrice; //Field offset: 0x79
	private bool _isUnlocked; //Field offset: 0x7A

	public bool IsUnlocked
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public bool ShowHardCurrencyPrice
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public bool ShowSoftCurrencyPrice
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public EntitlementUnlockSource UnlockSource
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public EntitlementUnlockSourceVM() { }

	public bool get_IsUnlocked() { }

	public bool get_ShowHardCurrencyPrice() { }

	public bool get_ShowSoftCurrencyPrice() { }

	public EntitlementUnlockSource get_UnlockSource() { }

	private EntitlementUnlockSource GetUnlockSource(EntitlementConfig entitlementConfig) { }

	public void GoToUnlockSource() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_IsUnlocked(bool value) { }

	public void set_ShowHardCurrencyPrice(bool value) { }

	public void set_ShowSoftCurrencyPrice(bool value) { }

	public void set_UnlockSource(EntitlementUnlockSource value) { }

	public void StartHCPurchase() { }

	private void StartPurchase(SteamDigitalCurrencyType currencyType) { }

	public void StartSCPurchase() { }

	private void SteamConnected(SteamServersConnectedSignal _) { }

	private void SteamDisconnected(SteamServersDisconnectedSignal _) { }

}

