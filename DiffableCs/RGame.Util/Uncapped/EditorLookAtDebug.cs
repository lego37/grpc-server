namespace Uncapped;

public class EditorLookAtDebug : MonoBehaviour
{
	public Transform Target; //Field offset: 0x20
	public Transform RotateX; //Field offset: 0x28
	public Transform RotateY; //Field offset: 0x30
	public Transform RotateZ; //Field offset: 0x38
	public float RefreshTime; //Field offset: 0x40
	public bool FireAtTarget; //Field offset: 0x44
	public float FireCycleTime; //Field offset: 0x48
	public VisualEffect Muzzleflash; //Field offset: 0x50

	public EditorLookAtDebug() { }

}

