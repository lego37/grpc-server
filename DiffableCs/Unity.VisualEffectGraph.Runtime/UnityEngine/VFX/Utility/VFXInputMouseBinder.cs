namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Input Mouse Binder")]
[VFXBinder("Input/Mouse")]
internal class VFXInputMouseBinder : VFXBinderBase
{
	[FormerlySerializedAs("m_MouseLeftClickParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_MouseLeftClickProperty; //Field offset: 0x28
	[FormerlySerializedAs("m_MouseRightClickParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_MouseRightClickProperty; //Field offset: 0x30
	[FormerlySerializedAs("m_PositionParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Position", "UnityEngine.Vector3"}])]
	protected ExposedProperty m_PositionProperty; //Field offset: 0x38
	[FormerlySerializedAs("m_VelocityParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Vector3"}])]
	protected ExposedProperty m_VelocityProperty; //Field offset: 0x40
	public Camera Target; //Field offset: 0x48
	public float Distance; //Field offset: 0x50
	public bool SetVelocity; //Field offset: 0x54
	public bool CheckLeftClick; //Field offset: 0x55
	public bool CheckRightClick; //Field offset: 0x56
	private Vector3 m_PreviousPosition; //Field offset: 0x58

	public string MouseLeftClickProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string MouseRightClickProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string PositionProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string VelocityProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXInputMouseBinder() { }

	public string get_MouseLeftClickProperty() { }

	public string get_MouseRightClickProperty() { }

	public string get_PositionProperty() { }

	public string get_VelocityProperty() { }

	private Vector2 GetMousePosition() { }

	private bool IsLeftClickPressed() { }

	private bool IsRightClickPressed() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_MouseLeftClickProperty(string value) { }

	public void set_MouseRightClickProperty(string value) { }

	public void set_PositionProperty(string value) { }

	public void set_VelocityProperty(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

