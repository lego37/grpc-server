namespace Uncapped.UI;

public class PurchaseProcessingVM : ViewModel<ItemPurchaseModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <CheckSteamPurchaseState>d__15 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public PurchaseProcessingVM <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <CheckSteamPurchaseState>d__15(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private IUIObjectPool _pool; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private FrontServerIntegration _frontServer; //Field offset: 0x68
	private CoroutineHandle _purchaseUpdateHandle; //Field offset: 0x70
	private bool _isPurchaseCompleted; //Field offset: 0x74
	private SteamCraftItemsResults _craftResult; //Field offset: 0x78
	[SerializeField]
	private IntKey<UIPrefabType> _rewardConfirmationKey; //Field offset: 0x80
	[SerializeField]
	private float _minimumDisplayTime; //Field offset: 0x84
	private IntKey<Entitlement> _item; //Field offset: 0x88

	public private IntKey<Entitlement> Item
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public PurchaseProcessingVM() { }

	[IteratorStateMachine(typeof(<CheckSteamPurchaseState>d__15))]
	private IEnumerator<Single> CheckSteamPurchaseState() { }

	public IntKey<Entitlement> get_Item() { }

	public virtual void Initialize() { }

	private void PurchaseComplete(SteamCraftItemsResults result) { }

	private void PurchaseCompleteInternal(SteamCraftItemsResults result) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_Item(IntKey<Entitlement> value) { }

	private void ShowErrorPopup(CraftItemStatus status) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

