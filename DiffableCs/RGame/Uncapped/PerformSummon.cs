namespace Uncapped;

[CreateAssetMenu(fileName = "PerformSummon", menuName = "Scriptable Objects/Perform Action/Summon")]
public class PerformSummon : PerformAction
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18

	public PerformSummon() { }

	public virtual PerformActionConfig ToProto() { }

}

