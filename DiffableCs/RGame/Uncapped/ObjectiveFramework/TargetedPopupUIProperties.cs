namespace Uncapped.ObjectiveFramework;

public struct TargetedPopupUIProperties
{
	public bool IsTargetLocation; //Field offset: 0x0
	public MapMarkerDef LocationMarker; //Field offset: 0x8
	public float LocationRadius; //Field offset: 0x10
	public uint ArmyId; //Field offset: 0x14
	public IntKey<UnitType> TargetUnitType; //Field offset: 0x18
	public AssetReference ShowUIOnTarget; //Field offset: 0x20
	public LocalizedString Text; //Field offset: 0x28
	public float VerticalOffset; //Field offset: 0x30
	public float LifeTime; //Field offset: 0x34
	public bool OnlyTriggerOnce; //Field offset: 0x38

	private bool TargetLocation
	{
		private get { } //Length: 4
	}

	private bool TargetUnit
	{
		private get { } //Length: 7
	}

	private bool get_TargetLocation() { }

	private bool get_TargetUnit() { }

}

