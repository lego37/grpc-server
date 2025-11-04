namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Velocity Binder")]
[VFXBinder("Transform/Velocity")]
internal class VFXVelocityBinder : VFXBinderBase
{
	private static readonly float invalidPreviousTime; //Field offset: 0x0
	[FormerlySerializedAs("m_Parameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Vector3"}])]
	public ExposedProperty m_Property; //Field offset: 0x28
	public Transform Target; //Field offset: 0x30
	private float m_PreviousTime; //Field offset: 0x38
	private Vector3 m_PreviousPosition; //Field offset: 0x3C

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	private static VFXVelocityBinder() { }

	public VFXVelocityBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	public virtual void Reset() { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

