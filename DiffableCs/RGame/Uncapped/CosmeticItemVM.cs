namespace Uncapped;

public class CosmeticItemVM : ViewModel<CosmeticItemModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public CosmeticItemVM <>4__this; //Field offset: 0x0
		public CosmeticItem cosmeticItem; //Field offset: 0x0

		public <>c__DisplayClass47_0`1() { }

		internal void <LoadAssetToBindable>b__0(AsyncOperationHandle<T> handle) { }

	}

	[CompilerGenerated]
	private EntitlementVM <EntitlementVM>k__BackingField; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Can be null if no Material binding used, otherwise we NEED to have this to clear material override states.")]
	private GraphicMaterialOverride _materialOverride; //Field offset: 0x60
	private string _devName; //Field offset: 0x68
	private LocalizedString _cosmeticItemName; //Field offset: 0x70
	private LocalizedString _cosmeticItemDesc; //Field offset: 0x78
	private Color _color; //Field offset: 0x80
	private Sprite _sprite; //Field offset: 0x90
	private Material _material; //Field offset: 0x98
	private AnimationClip _animation; //Field offset: 0xA0
	private IntKey<CosmeticSlotLabel> _cosmeticType; //Field offset: 0xA8
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xB0
	private IAudioManager _audioManager; //Field offset: 0xB8
	private Cosmetics _cosmetics; //Field offset: 0xC0

	public AnimationClip Animation
	{
		 get { } //Length: 8
		 set { } //Length: 328
	}

	public Color Color
	{
		 get { } //Length: 14
		 set { } //Length: 158
	}

	public LocalizedString CosmeticItemDesc
	{
		 get { } //Length: 5
		 set { } //Length: 125
	}

	public LocalizedString CosmeticItemName
	{
		 get { } //Length: 5
		 set { } //Length: 125
	}

	public IntKey<CosmeticSlotLabel> CosmeticType
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public string DevName
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	public private EntitlementVM EntitlementVM
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Material Material
	{
		 get { } //Length: 8
		 set { } //Length: 349
	}

	public Sprite Sprite
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public CosmeticItemVM() { }

	[CompilerGenerated]
	private void <OnPlayItemPreview>b__44_0(AsyncOperationHandle<AudioContainer> handle) { }

	public virtual void Create() { }

	public AnimationClip get_Animation() { }

	public Color get_Color() { }

	public LocalizedString get_CosmeticItemDesc() { }

	public LocalizedString get_CosmeticItemName() { }

	public IntKey<CosmeticSlotLabel> get_CosmeticType() { }

	public string get_DevName() { }

	[CompilerGenerated]
	public EntitlementVM get_EntitlementVM() { }

	public Material get_Material() { }

	public Sprite get_Sprite() { }

	public virtual void Initialize() { }

	private void LoadAssetToBindable(AssetReferenceT<T> assetReference) { }

	public void OnPlayItemPreview() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ResetMaterialOverrides() { }

	public void set_Animation(AnimationClip value) { }

	public void set_Color(Color value) { }

	public void set_CosmeticItemDesc(LocalizedString value) { }

	public void set_CosmeticItemName(LocalizedString value) { }

	public void set_CosmeticType(IntKey<CosmeticSlotLabel> value) { }

	public void set_DevName(string value) { }

	[CompilerGenerated]
	private void set_EntitlementVM(EntitlementVM value) { }

	public void set_Material(Material value) { }

	public void set_Sprite(Sprite value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateAssetBindable(T newValue) { }

}

