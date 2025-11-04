namespace Uncapped;

public class CastAbilityNearLatestUnitCondition : Condition
{
	public IntKey<Ability> Ability; //Field offset: 0x18
	public uint ArmyId; //Field offset: 0x1C
	public List<IntKey`1<UnitType>> UnitTypes; //Field offset: 0x20
	public float Radius; //Field offset: 0x28
	public float HeightOffset; //Field offset: 0x2C
	public ConfirmationColor PreviewColor; //Field offset: 0x30
	public AssetReference AttackPreview; //Field offset: 0x38
	[Tooltip("Synchronizes the UI text (on the map at the specified location) to the currently active objective description")]
	public bool UseObjectiveDescriptionAtUILocation; //Field offset: 0x40
	public AssetReference UIOnLocation; //Field offset: 0x48
	public LocalizedString TextOnLocation; //Field offset: 0x50

	public CastAbilityNearLatestUnitCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private Transform GetFocusTransform(EventContext context) { }

}

