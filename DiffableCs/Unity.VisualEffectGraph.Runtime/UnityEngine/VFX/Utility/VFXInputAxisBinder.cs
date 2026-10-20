namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Input Axis Binder")]
[VFXBinder("Input/Axis")]
internal class VFXInputAxisBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_AxisParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	protected ExposedProperty m_AxisProperty; //Field offset: 0x28
	public string AxisName; //Field offset: 0x30
	public float AccumulateSpeed; //Field offset: 0x38
	public bool Accumulate; //Field offset: 0x3C

	public string AxisProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXInputAxisBinder() { }

	public string get_AxisProperty() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_AxisProperty(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

