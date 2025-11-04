namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Position Binder")]
[VFXBinder("Transform/Position")]
internal class VFXPositionBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Position", "UnityEngine.Vector3"}])]
	protected ExposedProperty m_Property; //Field offset: 0x28
	public Transform Target; //Field offset: 0x30

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXPositionBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

