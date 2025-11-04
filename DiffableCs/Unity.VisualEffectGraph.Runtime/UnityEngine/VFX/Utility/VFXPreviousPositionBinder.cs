namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Previous Position Binder")]
[VFXBinder("Transform/Position (Previous)")]
internal class VFXPreviousPositionBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Vector3"}])]
	public ExposedProperty m_Property; //Field offset: 0x28
	public Transform Target; //Field offset: 0x30
	private Vector3 oldPosition; //Field offset: 0x38

	public VFXPreviousPositionBinder() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

