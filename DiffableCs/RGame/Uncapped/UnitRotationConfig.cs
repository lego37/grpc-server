namespace Uncapped;

public class UnitRotationConfig
{
	[Range(0, 1800)]
	[Tooltip("Controls how fast the unit can turn. Values are specified in degrees/second.")]
	public float TurnSpeed; //Field offset: 0x10
	[Tooltip("True if units have a separate aiming rotation (ex. gunbot/mortar turret that spins independently of feet)")]
	public bool HasAimingRotation; //Field offset: 0x14
	[Range(0, 1800)]
	[Tooltip("For units with a separate aiming rotation, controls how fast the unit's aiming rotation can turn. Values are specified in degrees/second.")]
	public float AimingTurnSpeed; //Field offset: 0x18
	[Range(0, 3)]
	[Tooltip("Time in seconds after aiming rotation has no more target before it auto-rotates back to the default rotation")]
	public float AimingReturnDelay; //Field offset: 0x1C

	public UnitRotationConfig() { }

}

