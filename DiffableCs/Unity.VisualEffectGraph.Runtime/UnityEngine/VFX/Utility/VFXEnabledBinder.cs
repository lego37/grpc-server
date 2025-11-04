namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Enabled Binder")]
[VFXBinder("GameObject/Enabled")]
internal class VFXEnabledBinder : VFXBinderBase
{
	internal enum Check
	{
		ActiveInHierarchy = 0,
		ActiveSelf = 1,
	}

	public Check check; //Field offset: 0x28
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_Property; //Field offset: 0x30
	public GameObject Target; //Field offset: 0x38

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXEnabledBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

