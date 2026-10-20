namespace Uncapped;

[CreateAssetMenu(fileName = "PerformTeleportToNearest", menuName = "Scriptable Objects/Perform Action/Teleport To Nearest Target")]
public class PerformTeleportToNearest : PerformAction
{
	public IntKey<UnitType>[] FindUnitTypes; //Field offset: 0x18
	[FormerlySerializedAs("TeamFindType")]
	public ArmyFilterType ArmyFindType; //Field offset: 0x20
	[Range(0, 1000)]
	public float BiasTowardOrigin; //Field offset: 0x24
	public IntKey<PresentationLabel> LabelOnTarget; //Field offset: 0x28

	public PerformTeleportToNearest() { }

	public string GetErrorString() { }

	public virtual PerformActionConfig ToProto() { }

	public bool ValidateArmyFindType() { }

}

