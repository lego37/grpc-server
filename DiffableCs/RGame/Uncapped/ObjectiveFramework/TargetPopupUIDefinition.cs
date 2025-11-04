namespace Uncapped.ObjectiveFramework;

public class TargetPopupUIDefinition
{
	public TargetPopupUITypeEnum TargetType; //Field offset: 0x10
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x18
	public AbilityGroup[] TargetingAbilityGroup; //Field offset: 0x20
	public bool IsTargetLocation; //Field offset: 0x28
	public MapMarkerDef LocationMarker; //Field offset: 0x30
	public float LocationRadius; //Field offset: 0x38
	public uint ArmyId; //Field offset: 0x3C
	public IntKey<UnitType> TargetUnitType; //Field offset: 0x40
	public AssetReference ShowUIOnTarget; //Field offset: 0x48
	public LocalizedString Text; //Field offset: 0x50
	public float VerticalOffset; //Field offset: 0x58
	public float LifeTime; //Field offset: 0x5C
	public bool OnlyTriggerOnce; //Field offset: 0x60
	[HideInInspector]
	public bool Triggered; //Field offset: 0x61

	protected bool TargetLocation
	{
		 get { } //Length: 5
	}

	protected bool TargetTypeAbility
	{
		 get { } //Length: 8
	}

	protected bool TargetTypeConditional
	{
		 get { } //Length: 8
	}

	protected bool TargetUnit
	{
		 get { } //Length: 8
	}

	public TargetPopupUIDefinition() { }

	protected bool get_TargetLocation() { }

	protected bool get_TargetTypeAbility() { }

	protected bool get_TargetTypeConditional() { }

	protected bool get_TargetUnit() { }

}

