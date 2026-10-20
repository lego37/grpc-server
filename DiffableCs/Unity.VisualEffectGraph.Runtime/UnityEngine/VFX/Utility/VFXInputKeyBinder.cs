namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Input Key Press Binder")]
[VFXBinder("Input/Key")]
internal class VFXInputKeyBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_KeyParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_KeyProperty; //Field offset: 0x28
	[FormerlySerializedAs("m_KeySmoothParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Single"}])]
	protected ExposedProperty m_KeySmoothProperty; //Field offset: 0x30
	public KeyCode Key; //Field offset: 0x38
	public float SmoothSpeed; //Field offset: 0x3C
	public bool UseKeySmooth; //Field offset: 0x40
	private float m_CachedSmoothValue; //Field offset: 0x44

	public string KeyProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string KeySmoothProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXInputKeyBinder() { }

	public string get_KeyProperty() { }

	public string get_KeySmoothProperty() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_KeyProperty(string value) { }

	public void set_KeySmoothProperty(string value) { }

	private void Start() { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

