namespace UnityEngine.Rendering.HighDefinition;

public class InfluenceVolume : IVersionable<Version>, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__86_0(InfluenceVolume i) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass62_0
	{
		public Vector3 lookAtPositionWS; //Field offset: 0x0
		public Vector3 viewerPositionWS; //Field offset: 0xC

	}

	private enum Version
	{
		Initial = 0,
		SphereOffset = 1,
	}

	private static readonly MigrationDescription<Version, InfluenceVolume> k_Migration; //Field offset: 0x0
	[FormerlySerializedAs("m_ShapeType")]
	[SerializeField]
	private InfluenceShape m_Shape; //Field offset: 0x10
	[FormerlySerializedAs("m_BoxBaseSize")]
	[SerializeField]
	private Vector3 m_BoxSize; //Field offset: 0x14
	[FormerlySerializedAs("m_BoxInfluencePositiveFade")]
	[SerializeField]
	private Vector3 m_BoxBlendDistancePositive; //Field offset: 0x20
	[FormerlySerializedAs("m_BoxInfluenceNegativeFade")]
	[SerializeField]
	private Vector3 m_BoxBlendDistanceNegative; //Field offset: 0x2C
	[FormerlySerializedAs("m_BoxInfluenceNormalPositiveFade")]
	[SerializeField]
	private Vector3 m_BoxBlendNormalDistancePositive; //Field offset: 0x38
	[FormerlySerializedAs("m_BoxInfluenceNormalNegativeFade")]
	[SerializeField]
	private Vector3 m_BoxBlendNormalDistanceNegative; //Field offset: 0x44
	[FormerlySerializedAs("m_BoxPositiveFaceFade")]
	[SerializeField]
	private Vector3 m_BoxSideFadePositive; //Field offset: 0x50
	[FormerlySerializedAs("m_BoxNegativeFaceFade")]
	[SerializeField]
	private Vector3 m_BoxSideFadeNegative; //Field offset: 0x5C
	[FormerlySerializedAs("m_SphereBaseRadius")]
	[Min(0)]
	[SerializeField]
	private float m_SphereRadius; //Field offset: 0x68
	[FormerlySerializedAs("m_SphereInfluenceFade")]
	[SerializeField]
	private float m_SphereBlendDistance; //Field offset: 0x6C
	[FormerlySerializedAs("m_SphereInfluenceNormalFade")]
	[SerializeField]
	private float m_SphereBlendNormalDistance; //Field offset: 0x70
	[FormerlySerializedAs("editorAdvancedModeBlendDistancePositive")]
	[SerializeField]
	private Vector3 m_EditorAdvancedModeBlendDistancePositive; //Field offset: 0x74
	[FormerlySerializedAs("editorAdvancedModeBlendDistanceNegative")]
	[SerializeField]
	private Vector3 m_EditorAdvancedModeBlendDistanceNegative; //Field offset: 0x80
	[FormerlySerializedAs("editorSimplifiedModeBlendDistance")]
	[SerializeField]
	private float m_EditorSimplifiedModeBlendDistance; //Field offset: 0x8C
	[FormerlySerializedAs("editorAdvancedModeBlendNormalDistancePositive")]
	[SerializeField]
	private Vector3 m_EditorAdvancedModeBlendNormalDistancePositive; //Field offset: 0x90
	[FormerlySerializedAs("editorAdvancedModeBlendNormalDistanceNegative")]
	[SerializeField]
	private Vector3 m_EditorAdvancedModeBlendNormalDistanceNegative; //Field offset: 0x9C
	[FormerlySerializedAs("editorSimplifiedModeBlendNormalDistance")]
	[SerializeField]
	private float m_EditorSimplifiedModeBlendNormalDistance; //Field offset: 0xA8
	[FormerlySerializedAs("editorAdvancedModeEnabled")]
	[SerializeField]
	private bool m_EditorAdvancedModeEnabled; //Field offset: 0xAC
	[SerializeField]
	private Vector3 m_EditorAdvancedModeFaceFadePositive; //Field offset: 0xB0
	[SerializeField]
	private Vector3 m_EditorAdvancedModeFaceFadeNegative; //Field offset: 0xBC
	[ExcludeCopy]
	[SerializeField]
	private Version m_Version; //Field offset: 0xC8
	[ExcludeCopy]
	[FormerlySerializedAs("m_SphereBaseOffset")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private Vector3 m_ObsoleteSphereBaseOffset; //Field offset: 0xCC
	[ExcludeCopy]
	[FormerlySerializedAs("m_BoxBaseOffset")]
	[FormerlySerializedAs("m_Offset")]
	[SerializeField]
	private Vector3 m_ObsoleteOffset; //Field offset: 0xD8

	public Vector3 boxBlendDistanceNegative
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxBlendDistancePositive
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxBlendNormalDistanceNegative
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxBlendNormalDistancePositive
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxBlendNormalOffset
	{
		 get { } //Length: 111
	}

	public Vector3 boxBlendNormalSize
	{
		 get { } //Length: 108
	}

	public Vector3 boxBlendOffset
	{
		 get { } //Length: 111
	}

	public Vector3 boxBlendSize
	{
		 get { } //Length: 108
	}

	public Vector3 boxSideFadeNegative
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxSideFadePositive
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Vector3 boxSize
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	internal EnvShapeType envShape
	{
		internal get { } //Length: 12
	}

	public Vector3 extents
	{
		 get { } //Length: 326
	}

	[Obsolete("Only used for data migration purpose. Don't use this field.")]
	internal Vector3 obsoleteOffset
	{
		internal get { } //Length: 25
		internal set { } //Length: 22
	}

	public InfluenceShape shape
	{
		 get { } //Length: 112
		 set { } //Length: 876
	}

	public float sphereBlendDistance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float sphereBlendNormalDistance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public float sphereRadius
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.InfluenceVolume.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static InfluenceVolume() { }

	public InfluenceVolume() { }

	[CompilerGenerated]
	internal static void <ComputeFOVAt>g__GrowFOVToInclude|62_0(ref float fieldOfView, Vector3 positionWS, ref <>c__DisplayClass62_0 unnamed_param_2) { }

	public float ComputeFOVAt(Vector3 viewerPositionWS, Vector3 lookAtPositionWS, Matrix4x4 influenceToWorld) { }

	public Hash128 ComputeHash() { }

	internal void CopyTo(InfluenceVolume data) { }

	public Vector3 get_boxBlendDistanceNegative() { }

	public Vector3 get_boxBlendDistancePositive() { }

	public Vector3 get_boxBlendNormalDistanceNegative() { }

	public Vector3 get_boxBlendNormalDistancePositive() { }

	public Vector3 get_boxBlendNormalOffset() { }

	public Vector3 get_boxBlendNormalSize() { }

	public Vector3 get_boxBlendOffset() { }

	public Vector3 get_boxBlendSize() { }

	public Vector3 get_boxSideFadeNegative() { }

	public Vector3 get_boxSideFadePositive() { }

	public Vector3 get_boxSize() { }

	internal EnvShapeType get_envShape() { }

	public Vector3 get_extents() { }

	internal Vector3 get_obsoleteOffset() { }

	public InfluenceShape get_shape() { }

	public float get_sphereBlendDistance() { }

	public float get_sphereBlendNormalDistance() { }

	public float get_sphereRadius() { }

	internal BoundingSphere GetBoundingSphereAt(Vector3 position) { }

	internal Bounds GetBoundsAt(Vector3 position) { }

	private Vector3 GetExtents(InfluenceShape shape) { }

	internal Matrix4x4 GetInfluenceToWorld(Transform transform) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_boxBlendDistanceNegative(Vector3 value) { }

	public void set_boxBlendDistancePositive(Vector3 value) { }

	public void set_boxBlendNormalDistanceNegative(Vector3 value) { }

	public void set_boxBlendNormalDistancePositive(Vector3 value) { }

	public void set_boxSideFadeNegative(Vector3 value) { }

	public void set_boxSideFadePositive(Vector3 value) { }

	public void set_boxSize(Vector3 value) { }

	internal void set_obsoleteOffset(Vector3 value) { }

	public void set_shape(InfluenceShape value) { }

	public void set_sphereBlendDistance(float value) { }

	public void set_sphereBlendNormalDistance(float value) { }

	public void set_sphereRadius(float value) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.InfluenceVolume.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.InfluenceVolume.Version>.set_version(Version value) { }

}

