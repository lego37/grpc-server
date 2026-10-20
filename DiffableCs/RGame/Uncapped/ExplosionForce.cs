namespace Uncapped;

[ExecuteAlways]
public class ExplosionForce : MonoBehaviour, IInitializeHandler
{
	private const float MaxAngularVelocity = 100; //Field offset: 0x0
	[FormerlySerializedAs("ExlosionReferenceCenter")]
	public Transform ExplosionReferenceCenter; //Field offset: 0x20
	public Rigidbody[] IgnoreExplosion; //Field offset: 0x28
	public Rigidbody[] IgnoreDirectionalForce; //Field offset: 0x30
	public float ExpForce; //Field offset: 0x38
	public float AwayFromCenterBias; //Field offset: 0x3C
	public float UpBias; //Field offset: 0x40
	[Range(0, 100)]
	public float TorqueStrength; //Field offset: 0x44
	public bool OnEnableOnly; //Field offset: 0x48
	private Rigidbody[] _localRigidbody; //Field offset: 0x50

	public ExplosionForce() { }

	private void ApplyForce() { }

	public void ApplyForce(Vector3 dir) { }

	protected void Awake() { }

	protected void OnEnable() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

