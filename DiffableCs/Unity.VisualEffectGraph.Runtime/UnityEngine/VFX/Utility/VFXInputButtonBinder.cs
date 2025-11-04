namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Input Button Binder")]
[VFXBinder("Input/Button")]
internal class VFXInputButtonBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_ButtonParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_ButtonProperty; //Field offset: 0x28
	[FormerlySerializedAs("m_ButtonSmoothParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	protected ExposedProperty m_ButtonSmoothProperty; //Field offset: 0x30
	public string ButtonName; //Field offset: 0x38
	public float SmoothSpeed; //Field offset: 0x40
	public bool UseButtonSmooth; //Field offset: 0x44
	private float m_CachedSmoothValue; //Field offset: 0x48

	public string ButtonProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string ButtonSmoothProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXInputButtonBinder() { }

	public string get_ButtonProperty() { }

	public string get_ButtonSmoothProperty() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_ButtonProperty(string value) { }

	public void set_ButtonSmoothProperty(string value) { }

	private void Start() { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

