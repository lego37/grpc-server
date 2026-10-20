namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Sphere Collider Binder")]
[VFXBinder("Collider/Sphere")]
internal class VFXSphereBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Sphere", "UnityEditor.VFX.TSphere"}])]
	protected ExposedProperty m_Property; //Field offset: 0x28
	public SphereCollider Target; //Field offset: 0x30
	private ExposedProperty m_Old_Center; //Field offset: 0x38
	private ExposedProperty m_New_Center; //Field offset: 0x40
	private ExposedProperty m_Radius; //Field offset: 0x48

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public VFXSphereBinder() { }

	public string get_Property() { }

	public float GetSphereColliderScale(Vector3 scale) { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

