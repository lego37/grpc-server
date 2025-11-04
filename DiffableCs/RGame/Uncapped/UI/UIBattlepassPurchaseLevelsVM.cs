namespace Uncapped.UI;

public class UIBattlepassPurchaseLevelsVM : ViewModel<BattlePassRuntime>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RewardItemVM, IntKey`1<Entitlement>> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IntKey<Entitlement> <TravelToPurchaseSuccessPrompt>b__20_0(RewardItemVM item) { }

	}

	private ServiceManager _serviceManager; //Field offset: 0x58
	private IUIObjectPool _pool; //Field offset: 0x60
	private Stack<RewardItemVM> _levelPurchaseItems; //Field offset: 0x68
	[SerializeField]
	private RectTransform _rewardItemContainer; //Field offset: 0x70
	private uint _purchaseLevelCount; //Field offset: 0x78

	public bool HasEnoughCurrency
	{
		 get { } //Length: 369
	}

	public uint PurchaseLevelCount
	{
		 get { } //Length: 4
		 set { } //Length: 231
	}

	public uint TotalPurchasePrice
	{
		 get { } //Length: 133
	}

	public UIBattlepassPurchaseLevelsVM() { }

	public void CancelLevelPurchase() { }

	public void FinalizePurchase() { }

	public bool get_HasEnoughCurrency() { }

	public uint get_PurchaseLevelCount() { }

	public uint get_TotalPurchasePrice() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnLevelCountInputSubmitted(string input) { }

	public void PurchaseOneLessLevel() { }

	public void PurchaseOneMoreLevel() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_PurchaseLevelCount(uint value) { }

	private void TravelToPurchaseSuccessPrompt() { }

	private bool UpdateCurrencySufficiency() { }

	private uint UpdateTotalLevelPurchasePrice() { }

	private void UpgradeBattlePassLevel() { }

}

