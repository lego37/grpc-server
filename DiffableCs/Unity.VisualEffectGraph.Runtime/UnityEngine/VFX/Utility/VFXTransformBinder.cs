namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Transform Binder")]
[VFXBinder("Transform/Transform")]
internal class VFXTransformBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Transform"}])]
	protected ExposedProperty m_Property; //Field offset: 0x28
	public Transform Target; //Field offset: 0x30
	private ExposedProperty Position; //Field offset: 0x38
	private ExposedProperty Angles; //Field offset: 0x40
	private ExposedProperty Scale; //Field offset: 0x48

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public VFXTransformBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

