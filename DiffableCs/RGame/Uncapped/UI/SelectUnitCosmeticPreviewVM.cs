namespace Uncapped.UI;

public class SelectUnitCosmeticPreviewVM : ViewModel<SelectUnitCosmeticPreviewModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CosmeticItemEventCollectionKey, IntKey`1<EventCollection>> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IntKey<EventCollection> <GetSelectedUnitCosmeticEvents>b__16_0(CosmeticItemEventCollectionKey metadata) { }

	}

	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x68
	private Cosmetics _cosmetics; //Field offset: 0x70
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x78
	private UnitPreviewParameters _previewParameters; //Field offset: 0x80

	public private IntKey<UnitType> UnitType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public SelectUnitCosmeticPreviewVM() { }

	public IntKey<UnitType> get_UnitType() { }

	private IntKey<EventCollection>[] GetSelectedUnitCosmeticEvents() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_UnitType(IntKey<UnitType> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	public void UpdateSelectedUnitCosmetic(IntKey<CosmeticItem> item) { }

	private void UpdateSelectedUnitCosmetic(SelectCosmeticItemSignal selectedUnitCosmetic) { }

	private void UpdateUnitPreview() { }

}

