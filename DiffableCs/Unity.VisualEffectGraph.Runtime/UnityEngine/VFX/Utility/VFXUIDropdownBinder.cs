namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/UI Dropdown Binder")]
[VFXBinder("UI/Dropdown")]
internal class VFXUIDropdownBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Int32"}])]
	protected ExposedProperty m_Property; //Field offset: 0x28
	public Dropdown Target; //Field offset: 0x30

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXUIDropdownBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

