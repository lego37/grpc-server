namespace UnityEngine.VFX.Utility;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
internal class VFXRigidBodyCollisionEventBinder : VFXEventBinderBase
{
	private ExposedProperty positionParameter; //Field offset: 0x38
	private ExposedProperty directionParameter; //Field offset: 0x40

	public VFXRigidBodyCollisionEventBinder() { }

	private void OnCollisionEnter(Collision collision) { }

	protected virtual void SetEventAttribute(Object[] parameters) { }

}

