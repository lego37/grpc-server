namespace Uncapped.UI;

public class EmoteDisplayVM : ViewModel<EmoteDisplayModel>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public EmoteDisplayVM <>4__this; //Field offset: 0x10
		public IntKey<CosmeticItem> emoteCosmetic; //Field offset: 0x18
		public IntKey<CosmeticItem> portraitCosmetic; //Field offset: 0x1C

		public <>c__DisplayClass30_0() { }

		internal void <UpdateMaterial>b__0(AsyncOperationHandle<Material> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public EmoteDisplayVM <>4__this; //Field offset: 0x10
		public IntKey<CosmeticItem> emoteCosmetic; //Field offset: 0x18
		public IntKey<CosmeticItem> portraitCosmetic; //Field offset: 0x1C

		public <>c__DisplayClass31_0() { }

		internal void <UpdateAnimation>b__0(AsyncOperationHandle<AnimationClip> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public EmoteDisplayVM <>4__this; //Field offset: 0x10
		public IntKey<CosmeticItem> emoteCosmetic; //Field offset: 0x18
		public IntKey<CosmeticItem> portraitCosmetic; //Field offset: 0x1C

		public <>c__DisplayClass33_0() { }

		internal void <UpdateVfx>b__0(AsyncOperationHandle<VisualEffectAsset> handle) { }

	}

	private bool _pendingShowRequested; //Field offset: 0x58
	private UIContainer _uiContainer; //Field offset: 0x60
	[SerializeField]
	private TAnimCore _textAnimator; //Field offset: 0x68
	[SerializeField]
	private SoloAnimation _soloAnimation; //Field offset: 0x70
	[SerializeField]
	private AnimationClip _defaultAnimation; //Field offset: 0x78
	[SerializeField]
	private VisualEffect _vfxPlayer; //Field offset: 0x80
	[SerializeField]
	private GraphicMaterialOverride _materialOverride; //Field offset: 0x88
	private Material _material; //Field offset: 0x90
	private AnimationClip _animation; //Field offset: 0x98
	private VisualEffectAsset _vfx; //Field offset: 0xA0
	private LocalizedString _dialog; //Field offset: 0xA8
	private bool _isTypeWriter; //Field offset: 0xB0

	public AnimationClip Animation
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public LocalizedString Dialog
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public bool IsTypeWriter
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public Material Material
	{
		 get { } //Length: 8
		 set { } //Length: 186
	}

	public VisualEffectAsset Vfx
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public EmoteDisplayVM() { }

	public virtual void Create() { }

	public AnimationClip get_Animation() { }

	public LocalizedString get_Dialog() { }

	public bool get_IsTypeWriter() { }

	public Material get_Material() { }

	public VisualEffectAsset get_Vfx() { }

	public void Hide(bool instant) { }

	private void PlayAnimation() { }

	protected virtual void RefreshViewModel() { }

	private void ResetMaterialOverrides() { }

	public void set_Animation(AnimationClip value) { }

	public void set_Dialog(LocalizedString value) { }

	public void set_IsTypeWriter(bool value) { }

	public void set_Material(Material value) { }

	public void set_Vfx(VisualEffectAsset value) { }

	public void Show() { }

	private void UpdateAnimation(AssetReferenceT<AnimationClip> animationReference) { }

	private void UpdateMaterial(AssetReferenceT<Material> materialReference) { }

	private void UpdateVfx(AssetReferenceT<VisualEffectAsset> vfxReference) { }

}

