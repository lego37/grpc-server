namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Light Binder")]
[VFXBinder("Utility/Light")]
internal class VFXLightBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_ColorParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Color"}])]
	protected ExposedProperty m_ColorProperty; //Field offset: 0x28
	[FormerlySerializedAs("m_BrightnessParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	protected ExposedProperty m_BrightnessProperty; //Field offset: 0x30
	[FormerlySerializedAs("m_RadiusParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	protected ExposedProperty m_RadiusProperty; //Field offset: 0x38
	public Light Target; //Field offset: 0x40
	public bool BindColor; //Field offset: 0x48
	public bool BindBrightness; //Field offset: 0x49
	public bool BindRadius; //Field offset: 0x4A

	public string BrightnessProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string ColorProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string RadiusProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXLightBinder() { }

	public string get_BrightnessProperty() { }

	public string get_ColorProperty() { }

	public string get_RadiusProperty() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_BrightnessProperty(string value) { }

	public void set_ColorProperty(string value) { }

	public void set_RadiusProperty(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

