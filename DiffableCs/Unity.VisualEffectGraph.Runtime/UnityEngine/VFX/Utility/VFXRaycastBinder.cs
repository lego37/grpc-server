namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Raycast Binder")]
[VFXBinder("Physics/Raycast")]
internal class VFXRaycastBinder : VFXBinderBase
{
	internal enum Space
	{
		Local = 0,
		World = 1,
	}

	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Position"}])]
	protected ExposedProperty m_TargetPosition; //Field offset: 0x28
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.DirectionType"}])]
	protected ExposedProperty m_TargetNormal; //Field offset: 0x30
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_TargetHit; //Field offset: 0x38
	protected ExposedProperty m_TargetPosition_position; //Field offset: 0x40
	protected ExposedProperty m_TargetNormal_direction; //Field offset: 0x48
	public GameObject RaycastSource; //Field offset: 0x50
	public Vector3 RaycastDirection; //Field offset: 0x58
	public Space RaycastDirectionSpace; //Field offset: 0x64
	public LayerMask Layers; //Field offset: 0x68
	public float MaxDistance; //Field offset: 0x6C
	private RaycastHit m_HitInfo; //Field offset: 0x70

	public string TargetHit
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string TargetNormal
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public string TargetPosition
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public VFXRaycastBinder() { }

	public string get_TargetHit() { }

	public string get_TargetNormal() { }

	public string get_TargetPosition() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void set_TargetHit(string value) { }

	public void set_TargetNormal(string value) { }

	public void set_TargetPosition(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

