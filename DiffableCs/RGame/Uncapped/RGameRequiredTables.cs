namespace Uncapped;

[CreateAssetMenu(fileName = "RGameRequiredTables", menuName = "Scriptable Objects/RGameRequiredTables")]
public class RGameRequiredTables : ScriptableObject
{
	public AssetReferenceT<LargeGroupAudioTable> LargeGroupAudioTable; //Field offset: 0x18
	public AssetReferenceT<UnitTable> UnitTable; //Field offset: 0x20
	public AssetReferenceT<ModifierTable> ModifierTable; //Field offset: 0x28
	public AssetReferenceT<EntityLabelTable> EntityTable; //Field offset: 0x30
	public AssetReferenceT<EntitySpriteTable> EntitySpriteTable; //Field offset: 0x38
	public AssetReferenceT<MaterialPropertyTweenTable> MaterialPropertyTweenTable; //Field offset: 0x40
	public AssetReferenceT<AnimatorParameterTable> AnimatorParameterTable; //Field offset: 0x48
	public AssetReferenceT<AttackModifierTable> AttackModifierTable; //Field offset: 0x50
	public AssetReferenceT<CursorTable> CursorTable; //Field offset: 0x58
	public AssetReferenceT<MaterialPropertyNameTable> MaterialPropertyNameTable; //Field offset: 0x60
	public AssetReferenceT<ButtonTable> ButtonTable; //Field offset: 0x68
	public AssetReferenceT<StatusEffectTable> StatusEffectTable; //Field offset: 0x70
	public AssetReferenceT<AbilityPresentationTable> AbilityPresentationTable; //Field offset: 0x78
	public AssetReferenceT<ActiveAbilityGroupTable> ActiveAbilityGroupTable; //Field offset: 0x80
	public AssetReferenceT<EventRequirementTable> EventRequirementTable; //Field offset: 0x88
	public AssetReferenceT<AbilityTable> AbilityTable; //Field offset: 0x90
	public AssetReferenceT<UnitPreviewTable> UnitPreviewTable; //Field offset: 0x98
	public AssetReferenceT<EventRequirementDataTable> EventRequirementDataTable; //Field offset: 0xA0
	public AssetReferenceT<UnitDetailsFieldConfigTable> UnitDetailsTable; //Field offset: 0xA8
	public AssetReferenceT<TargetPriorityFilterTable> PriorityTargetTable; //Field offset: 0xB0
	public AssetReferenceT<PresentationLabelTable> PresentationLabelTable; //Field offset: 0xB8
	public AssetReferenceT<EventCollectionTable> EventCollectionTable; //Field offset: 0xC0
	public AssetReferenceT<CosmeticItemTable> CosmeticItemTable; //Field offset: 0xC8
	public AssetReferenceT<CosmeticSlotLabelTable> CosmeticSlotLabelTable; //Field offset: 0xD0
	public AssetReferenceT<CosmeticSlotTable> CosmeticSlotTable; //Field offset: 0xD8
	public AssetReferenceT<TransformLabelTable> TransformLabelTable; //Field offset: 0xE0
	public AssetReferenceT<UIPrefabTable> UIPrefabTable; //Field offset: 0xE8
	public AssetReferenceT<UIButtonAudioTable> UIButtonAudioTable; //Field offset: 0xF0
	public AssetReferenceT<UIContainerAudioTable> UIContainerAudioTable; //Field offset: 0xF8
	public AssetReferenceT<UIDragAndDropAudioTable> UIDragAndDropAudioTable; //Field offset: 0x100
	public AssetReferenceT<UIAnimatorAudioTable> UIAnimatorAudioTable; //Field offset: 0x108
	public AssetReferenceT<PlaySoundNodeAudioTable> PlaySoundNodeAudioTable; //Field offset: 0x110
	public AssetReferenceT<ColorTable> ColorTable; //Field offset: 0x118
	public AssetReferenceT<AlertEventTable> AlertEventTable; //Field offset: 0x120
	public AssetReferenceT<AlertEventRequirementTable> AlertEventRequirementTable; //Field offset: 0x128
	public AssetReferenceT<PingTable> PingTable; //Field offset: 0x130
	public AssetReferenceT<SeasonTable> SeasonTable; //Field offset: 0x138
	public AssetReferenceT<QuestTable> QuestTable; //Field offset: 0x140
	public AssetReferenceT<KeyboardTranslationTable> KeyboardTranslationTable; //Field offset: 0x148
	public AssetReferenceT<AbilityRepeatTimeTable> RepeatableAbilityTimeTable; //Field offset: 0x150
	public AssetReferenceT<PlayerInputActionTable> PlayerInputActionTable; //Field offset: 0x158
	public AssetReferenceT<InputActionPanelMappingTable> InputActionPanelMappingTable; //Field offset: 0x160
	public AssetReferenceT<OptionSettingTable> OptionSettingTable; //Field offset: 0x168
	public AssetReferenceT<MenuUIStateTable> MenuUIStateTable; //Field offset: 0x170
	public AssetReferenceT<DirectionalSectorPriorityFilterTable> DirectionalSectorPriorityFilterTable; //Field offset: 0x178
	public AssetReferenceT<AIProfileTable> AIProfileTable; //Field offset: 0x180
	public AssetReferenceT<IngameMusicTrackTable> IngameMusicTrackTable; //Field offset: 0x188
	public AssetReferenceT<EntityConfigPredicateTable> EntityConfigPredicateTable; //Field offset: 0x190
	public AssetReferenceT<SoundEventLimiterTable> SoundEventLimiterTable; //Field offset: 0x198
	public AssetReferenceT<SurveyTable> SurveyTable; //Field offset: 0x1A0

	public RGameRequiredTables() { }

	public List<Task> LoadAll() { }

	public List<Task> LoadAllPreMenuTable() { }

	public void LoadInBackground() { }

}

