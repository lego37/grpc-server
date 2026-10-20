namespace Uncapped.UI;

[RequireComponent(typeof(ShopPurchaseItemVM))]
public class UIShopBPPurchaseVM : ViewModel<BattlePassRuntime>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ProgressionRewardItemRuntime, IEnumerable`1<RewardItemEntitlement>> <>9__17_0; //Field offset: 0x8
		public static Func<RewardItemEntitlement, IntKey`1<Entitlement>> <>9__17_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<RewardItemEntitlement> <FinalizeBattlePassPurchase>b__17_0(ProgressionRewardItemRuntime item) { }

		internal IntKey<Entitlement> <FinalizeBattlePassPurchase>b__17_1(RewardItemEntitlement entitlement) { }

	}

	private ServiceManager _serviceManager; //Field offset: 0x58
	private MockShopData _mockShopData; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private ShopPurchaseItemVM _shopPurchaseItemDialog; //Field offset: 0x70
	[SerializeField]
	private RectTransform _rewardItemContainer; //Field offset: 0x78
	private List<RewardItemVM> _rewardItems; //Field offset: 0x80
	private List<IntKey`1<Entitlement>> _rewardItemEntitlements; //Field offset: 0x88
	private uint _battlePassId; //Field offset: 0x90

	public uint BattlePassId
	{
		 get { } //Length: 7
		 set { } //Length: 135
	}

	public UIShopBPPurchaseVM() { }

	private void ClearGrid() { }

	public virtual void Create() { }

	private void CreateBundleItemDisplay() { }

	public void FinalizeBattlePassPurchase() { }

	public uint get_BattlePassId() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_BattlePassId(uint value) { }

}

