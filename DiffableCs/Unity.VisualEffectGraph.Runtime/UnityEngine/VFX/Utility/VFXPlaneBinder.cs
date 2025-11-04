namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Plane Binder")]
[VFXBinder("Utility/Plane")]
internal class VFXPlaneBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Plane"}])]
	protected ExposedProperty m_Property; //Field offset: 0x28
	public Transform Target; //Field offset: 0x30
	private ExposedProperty Position; //Field offset: 0x38
	private ExposedProperty Normal; //Field offset: 0x40

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public VFXPlaneBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

