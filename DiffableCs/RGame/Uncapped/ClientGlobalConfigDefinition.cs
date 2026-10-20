namespace Uncapped;

[CreateAssetMenu(fileName = "ClientGlobalConfigDefinition", menuName = "Scriptable Objects/Client Global Configuration")]
public class ClientGlobalConfigDefinition : ScriptableObject
{
	public AllArmyColors AllArmyColors; //Field offset: 0x18
	public GlobalProgressBarConfig ProgressBarConfig; //Field offset: 0x20
	[Range(0, 1)]
	[SerializeField]
	private float _deathRagdollPercentage; //Field offset: 0x48
	[SerializeField]
	private SelectionVisualConfig _selectionVisualConfig; //Field offset: 0x50
	public AbilityGroup MoveAbilityGroup; //Field offset: 0x58
	public AbilityGroup RallyPointAbilityGroup; //Field offset: 0x60
	public AbilityGroup AttackAbilityGroup; //Field offset: 0x68
	public AbilityGroup TransportAbilityGroup; //Field offset: 0x70
	public AbilityGroup SprayAbilityGroup; //Field offset: 0x78
	public LocalizedString MissingAbility; //Field offset: 0x80
	public AbilityGroup Foundry; //Field offset: 0x88
	public AbilityGroup AdvFoundry; //Field offset: 0x90
	public AbilityGroup StarForge; //Field offset: 0x98
	public AbilityGroup AdvStarForge; //Field offset: 0xA0
	public AssetReferenceT<EnumToColorKeyTransformer> EntitlementRarityEnumToColorTransformer; //Field offset: 0xA8
	public AssetReferenceT<EnumToColorKeyTransformer> EntitlementRarityEnumToColorTintTransformer; //Field offset: 0xB0
	public Deck[] PremadeDecks; //Field offset: 0xB8
	public Cosmetics[] PremadeCosmetics; //Field offset: 0xC0
	public IntKey<CosmeticSlot> FatalityCosmeticSlot; //Field offset: 0xC8
	public IntKey<CosmeticSlot> ArmyColorCosmeticSlot; //Field offset: 0xCC
	public IntKey<CosmeticSlot> HQSkinCosmeticSlot; //Field offset: 0xD0
	public IntKey<CosmeticSlot> ExpansionSkinCosmeticSlot; //Field offset: 0xD4
	public IntKey<CosmeticSlot> WorkerSkinCosmeticSlot; //Field offset: 0xD8
	public IntKey<CosmeticSlot> PortraitCosmeticSlot; //Field offset: 0xDC
	public IntKey<CosmeticSlot> BannerCosmeticSlot; //Field offset: 0xE0
	public IntKey<CosmeticSlot> EmoteCosmeticSlot1; //Field offset: 0xE4
	public IntKey<CosmeticSlot> EmoteCosmeticSlot2; //Field offset: 0xE8
	public IntKey<CosmeticSlot> EmoteCosmeticSlot3; //Field offset: 0xEC
	public IntKey<CosmeticSlot> EmoteCosmeticSlot4; //Field offset: 0xF0
	public IntKey<CosmeticSlot> SprayCosmeticSlot; //Field offset: 0xF4
	public CosmeticSlotLabelFilter EmoteCosmeticSlotLabelFilter; //Field offset: 0xF8
	public ProvingGroundsDefinition ProvingGrounds; //Field offset: 0x100
	public IntKey<SeasonSource> CurrentSeason; //Field offset: 0x108
	public UnitSlotClientConfigDefinition UnitSlotClientConfig; //Field offset: 0x110
	public UnitCounterClientConfig UnitCounterClientConfig; //Field offset: 0x118
	public DamageModifierDisplayConfig DamageModifierDisplayConfig; //Field offset: 0x120
	public LocalizedString AIName; //Field offset: 0x128
	public MapMarkerDef EnemyHQMarker; //Field offset: 0x130
	public ReconnectingClientConfig ReconnectingClientConfig; //Field offset: 0x138
	public float RepresentativeRadius; //Field offset: 0x140
	public IntKey<Ability>[] RepresentativeAbilityRequirement; //Field offset: 0x148
	public IntKey<PresentationLabel> RepresentativeLabel; //Field offset: 0x150
	public IntKey<PresentationLabel> ContinuationRepresentativeLabel; //Field offset: 0x154
	public int StompFurthestThresholdSqrMag; //Field offset: 0x158
	public int UnitSFXLimitThreshold; //Field offset: 0x15C
	public int UnitSFXMaxSoundEvents; //Field offset: 0x160
	public int UnitSFXLoopLimitThreshold; //Field offset: 0x164
	public SpectatorPlaybackSettings SpectatorPlaybackSettings; //Field offset: 0x168
	public SpectatorCameraSettings SpectatorCameraSettings; //Field offset: 0x170
	public GameSystemSettings GameSystemSettings; //Field offset: 0x178
	public TailoredUXConfiguration TailoredUxConfig; //Field offset: 0x180
	public LoadingTooltips LoadingTooltips; //Field offset: 0x188
	public Render3DUnitConfig UIRender3DUnitConfig; //Field offset: 0x190
	public IntKey<Entitlement>[] CBTOnlyEntitlements; //Field offset: 0x198
	public DeckRecommendationDefinition[] RecommendedDecks; //Field offset: 0x1A0

	public float DeathRagdollPercentage
	{
		 get { } //Length: 6
	}

	public SelectionVisualConfig SelectionVisualConfig
	{
		 get { } //Length: 5
	}

	public ClientGlobalConfigDefinition() { }

	public float get_DeathRagdollPercentage() { }

	public SelectionVisualConfig get_SelectionVisualConfig() { }

}

