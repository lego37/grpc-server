namespace Uncapped;

[CreateAssetMenu(fileName = "PerformTeleport", menuName = "Scriptable Objects/Perform Action/Teleport")]
public class PerformTeleport : PerformAction
{
	[Range(0, 1000)]
	public float DistanceLimit; //Field offset: 0x18

	public PerformTeleport() { }

	public virtual PerformActionConfig ToProto() { }

}

