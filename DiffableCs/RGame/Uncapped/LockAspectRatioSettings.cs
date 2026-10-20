namespace Uncapped;

[CreateAssetMenu(fileName = "LockAspectRatioSettings", menuName = "Scriptable Objects/Camera/LockAspectRatioSettings")]
public class LockAspectRatioSettings : ScriptableObject
{
	public float TargetAspectRatio; //Field offset: 0x18
	[Tooltip("If aspect ratio is within the allowance amount, then use that aspect ratio")]
	public float Allowance; //Field offset: 0x1C

	public LockAspectRatioSettings() { }

}

