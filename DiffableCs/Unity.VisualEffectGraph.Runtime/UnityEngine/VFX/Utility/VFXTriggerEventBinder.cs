namespace UnityEngine.VFX.Utility;

[RequireComponent(typeof(Collider))]
internal class VFXTriggerEventBinder : VFXEventBinderBase
{
	internal enum Activation
	{
		OnEnter = 0,
		OnExit = 1,
		OnStay = 2,
	}

	public List<Collider> colliders; //Field offset: 0x38
	public Activation activation; //Field offset: 0x40
	private ExposedProperty positionParameter; //Field offset: 0x48

	public VFXTriggerEventBinder() { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	private void OnTriggerStay(Collider other) { }

	protected virtual void SetEventAttribute(Object[] parameters) { }

}

