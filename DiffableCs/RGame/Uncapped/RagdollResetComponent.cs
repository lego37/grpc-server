namespace Uncapped;

[ExecuteAlways]
public class RagdollResetComponent : MonoBehaviour, IReleaseHandler
{
	private Vector3[] _localPosition; //Field offset: 0x20
	private Quaternion[] _localRotations; //Field offset: 0x28
	private Rigidbody[] _rigids; //Field offset: 0x30

	public RagdollResetComponent() { }

	protected void Awake() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

