namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Hierarchy to Attribute Map Binder")]
[VFXBinder("Point Cache/Hierarchy to Attribute Map")]
internal class VFXHierarchyAttributeMapBinder : VFXBinderBase
{
	private struct Bone
	{
		public Transform source; //Field offset: 0x0
		public float sourceRadius; //Field offset: 0x8
		public Transform target; //Field offset: 0x10
		public float targetRadius; //Field offset: 0x18

	}

	internal enum RadiusMode
	{
		Fixed = 0,
		Interpolate = 1,
	}

	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.UInt32"}])]
	protected ExposedProperty m_BoneCount; //Field offset: 0x28
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Texture2D"}])]
	protected ExposedProperty m_PositionMap; //Field offset: 0x30
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Texture2D"}])]
	protected ExposedProperty m_TargetPositionMap; //Field offset: 0x38
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Texture2D"}])]
	protected ExposedProperty m_RadiusPositionMap; //Field offset: 0x40
	public Transform HierarchyRoot; //Field offset: 0x48
	public float DefaultRadius; //Field offset: 0x50
	public uint MaximumDepth; //Field offset: 0x54
	public RadiusMode Radius; //Field offset: 0x58
	private Texture2D position; //Field offset: 0x60
	private Texture2D targetPosition; //Field offset: 0x68
	private Texture2D radius; //Field offset: 0x70
	private List<Bone> bones; //Field offset: 0x78

	public VFXHierarchyAttributeMapBinder() { }

	private List<Bone> ChildrenOf(Transform source, uint depth) { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateData() { }

	private void UpdateHierarchy() { }

}

