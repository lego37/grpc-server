namespace UnityEngine.Rendering.HighDefinition;

public class ProxyVolume : IVersionable<Version>, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__27_0(ProxyVolume p) { }

		internal void <.cctor>b__27_1(ProxyVolume p) { }

	}

	private enum Version
	{
		Initial = 0,
		InfiniteProjectionInShape = 1,
		ForcePositiveSize = 2,
	}

	private static readonly MigrationDescription<Version, ProxyVolume> k_Migration; //Field offset: 0x0
	[FormerlySerializedAs("m_ShapeType")]
	[SerializeField]
	private ProxyShape m_Shape; //Field offset: 0x10
	[Min(0)]
	[SerializeField]
	private Vector3 m_BoxSize; //Field offset: 0x14
	[Min(0)]
	[SerializeField]
	private float m_SphereRadius; //Field offset: 0x20
	[SerializeField]
	private Version m_CSVersion; //Field offset: 0x24
	[FormerlySerializedAs("m_SphereInfiniteProjection")]
	[Obsolete("For data migration")]
	[SerializeField]
	private bool m_ObsoleteSphereInfiniteProjection; //Field offset: 0x28
	[FormerlySerializedAs("m_BoxInfiniteProjection")]
	[Obsolete("Kept only for compatibility. Use m_Shape instead")]
	[SerializeField]
	private bool m_ObsoleteBoxInfiniteProjection; //Field offset: 0x29

	public Vector3 boxSize
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	internal Vector3 extents
	{
		internal get { } //Length: 276
	}

	public private ProxyShape shape
	{
		 get { } //Length: 112
		private set { } //Length: 876
	}

	public float sphereRadius
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.ProxyVolume.Version>.version
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	private static ProxyVolume() { }

	public ProxyVolume() { }

	internal Hash128 ComputeHash() { }

	public Vector3 get_boxSize() { }

	internal Vector3 get_extents() { }

	public ProxyShape get_shape() { }

	public float get_sphereRadius() { }

	private Vector3 GetExtents(ProxyShape shape) { }

	public void set_boxSize(Vector3 value) { }

	private void set_shape(ProxyShape value) { }

	public void set_sphereRadius(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.ProxyVolume.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.ProxyVolume.Version>.set_version(Version value) { }

}

