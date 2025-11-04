namespace Uncapped;

public class FreeUnitRotationRuntime
{
	private HashSet<IntKey`1<UnitType>> _fastLookUp; //Field offset: 0x10
	private DateTime _date; //Field offset: 0x18

	public FreeUnitRotationRuntime() { }

	public void FromProto(FreeUnitRotationConfig proto) { }

	public bool IsUnitFree(IntKey<UnitType> unitKey) { }

}

