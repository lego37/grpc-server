namespace Uncapped;

[CreateAssetMenu(fileName = "CosmeticDefinition", menuName = "Scriptable Objects/Cosmetic Definition", order = 2)]
public class CosmeticDefinition : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CosmeticItemArmyColorsReference, CosmeticArmyColors> <>9__23_0; //Field offset: 0x8
		public static Func<CosmeticItemPortraitEmotions, RefLinqEnumerable`2<PortraitEmotion, ArrayEnumerator`1<PortraitEmotion>>> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CosmeticArmyColors <get_ArmyColors>b__23_0(CosmeticItemArmyColorsReference armyColors) { }

		internal RefLinqEnumerable<PortraitEmotion, ArrayEnumerator`1<PortraitEmotion>> <TryGetPortraitEmotionMaterialAssetReference>b__27_0(CosmeticItemPortraitEmotions portraitEmotions) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public Emotion emotion; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <TryGetPortraitEmotionMaterialAssetReference>b__1(PortraitEmotion portraitEmotion) { }

	}

	private LocalizedString _localizedName; //Field offset: 0x18
	private LocalizedString _localizedDesc; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RarityType <ExplicitRarity>k__BackingField; //Field offset: 0x28
	public IntKey<CosmeticSlotLabel> Label; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("The internal/developer facing name. This will be used to automatically infer different localization keys.e.g. if the internal name is 'IronSonsSkin', we will automatically look for a loc key called 'IronSonsSkin_Desc' in the corresponding localization table.")]
	private string _devName; //Field offset: 0x30
	public IntKey<FactionType> Faction; //Field offset: 0x38
	[SerializeReference]
	public ICosmeticItemMetadata[] Metadata; //Field offset: 0x40
	private CosmeticArmyColors _cachedArmyColors; //Field offset: 0x48
	public float InGamePreviewFOVOffset; //Field offset: 0x50
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x54

	public CosmeticArmyColors ArmyColors
	{
		 get { } //Length: 1132
	}

	public LocalizedString Description
	{
		 get { } //Length: 459
	}

	public private RarityType ExplicitRarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsRarityInferredFromEntitlement
	{
		 get { } //Length: 101
	}

	public LocalizedString Name
	{
		 get { } //Length: 461
	}

	public CosmeticDefinition() { }

	private LocalizedString EnsureDescription() { }

	private LocalizedString EnsureName() { }

	private string GenerateLocalizationKey() { }

	public CosmeticArmyColors get_ArmyColors() { }

	public LocalizedString get_Description() { }

	[CompilerGenerated]
	public RarityType get_ExplicitRarity() { }

	public bool get_IsRarityInferredFromEntitlement() { }

	public LocalizedString get_Name() { }

	public string GetDevName() { }

	public string GetLocalizedDevName() { }

	[CompilerGenerated]
	private void set_ExplicitRarity(RarityType value) { }

	public virtual string ToString() { }

	public bool TryGetAnimationAssetReference(out AssetReferenceT<AnimationClip>& assetReferenceAnimation) { }

	public bool TryGetAnnoucerAssetReference(out CosmeticAnnouncerAssetReference annoucerReference) { }

	public bool TryGetEmoteAssetReference(out CosmeticEmoteAssetReference emoteAssetReference) { }

	public bool TryGetMaterialAssetReference(out AssetReferenceT<Material>& assetReferenceMaterial) { }

	public bool TryGetPortraitEmotionMaterialAssetReference(Emotion emotion, out AssetReferenceT<Material>& assetReferenceMaterial) { }

	public bool TryGetSpriteAssetReference(out AssetReferenceSprite assetReferenceSprite) { }

	public bool TryGetVideoAssetReference(out CosmeticItemAssetReferenceVideo assetReferenceVideo) { }

}

