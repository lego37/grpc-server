namespace Uncapped;

public class UnitCountInRegionEqualsCondition : Condition
{
	public MapMarkerDef PrimaryMapMarker; //Field offset: 0x18
	public MapMarkerDef SecondaryMapMarker; //Field offset: 0x20
	public float Radius; //Field offset: 0x28
	public uint ArmyId; //Field offset: 0x2C
	public int TargetCount; //Field offset: 0x30
	public bool IncludeBuildingsAndWorkers; //Field offset: 0x34

	public UnitCountInRegionEqualsCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

