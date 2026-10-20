namespace UnityEngine.Rendering.HighDefinition;

public struct CameraSettings
{
	internal struct BufferClearing
	{
		[Obsolete("Since 2019.3, use BufferClearing.NewDefault() instead.")]
		public static readonly BufferClearing default; //Field offset: 0x0
		public ClearColorMode clearColorMode; //Field offset: 0x0
		[ColorUsage(True, True)]
		public Color backgroundColorHDR; //Field offset: 0x4
		public bool clearDepth; //Field offset: 0x14

		private static BufferClearing() { }

		public static BufferClearing NewDefault() { }

	}

	internal struct Culling
	{
		[Obsolete("Since 2019.3, use Culling.NewDefault() instead.")]
		public static readonly Culling default; //Field offset: 0x0
		public bool useOcclusionCulling; //Field offset: 0x0
		public LayerMask cullingMask; //Field offset: 0x4
		public ulong sceneCullingMaskOverride; //Field offset: 0x8

		private static Culling() { }

		public static Culling NewDefault() { }

	}

	internal struct Frustum
	{
		internal enum Mode
		{
			ComputeProjectionMatrix = 0,
			UseProjectionMatrixField = 1,
		}

		public const float MinNearClipPlane = 1E-05; //Field offset: 0x0
		public const float MinFarClipPlane = 0,0001; //Field offset: 0x0
		[Obsolete("Since 2019.3, use Frustum.NewDefault() instead.")]
		public static readonly Frustum default; //Field offset: 0x0
		public Mode mode; //Field offset: 0x0
		public float aspect; //Field offset: 0x4
		[FormerlySerializedAs("farClipPlane")]
		public float farClipPlaneRaw; //Field offset: 0x8
		[FormerlySerializedAs("nearClipPlane")]
		public float nearClipPlaneRaw; //Field offset: 0xC
		[Range(1, 179)]
		public float fieldOfView; //Field offset: 0x10
		public Matrix4x4 projectionMatrix; //Field offset: 0x14

		public float farClipPlane
		{
			 get { } //Length: 21
		}

		public float nearClipPlane
		{
			 get { } //Length: 16
		}

		private static Frustum() { }

		public Matrix4x4 ComputeProjectionMatrix() { }

		public float get_farClipPlane() { }

		public float get_nearClipPlane() { }

		public Matrix4x4 GetUsedProjectionMatrix() { }

		public static Frustum NewDefault() { }

	}

	internal struct Volumes
	{
		[Obsolete("Since 2019.3, use Volumes.NewDefault() instead.")]
		public static readonly Volumes default; //Field offset: 0x0
		public LayerMask layerMask; //Field offset: 0x0
		public Transform anchorOverride; //Field offset: 0x8

		private static Volumes() { }

		public static Volumes NewDefault() { }

	}

	[Obsolete("Since 2019.3, use CameraSettings.defaultCameraSettingsNonAlloc instead.")]
	public static readonly CameraSettings default; //Field offset: 0x0
	public static readonly CameraSettings defaultCameraSettingsNonAlloc; //Field offset: 0x108
	public bool customRenderingSettings; //Field offset: 0x0
	public FrameSettings renderingPathCustomFrameSettings; //Field offset: 0x8
	public FrameSettingsOverrideMask renderingPathCustomFrameSettingsOverrideMask; //Field offset: 0x48
	public BufferClearing bufferClearing; //Field offset: 0x58
	public Volumes volumes; //Field offset: 0x70
	public Frustum frustum; //Field offset: 0x80
	public Culling culling; //Field offset: 0xD8
	public bool invertFaceCulling; //Field offset: 0xE8
	public FlipYMode flipYMode; //Field offset: 0xEC
	public LayerMask probeLayerMask; //Field offset: 0xF0
	public FrameSettingsRenderType defaultFrameSettings; //Field offset: 0xF4
	internal float probeRangeCompressionFactor; //Field offset: 0xF8
	[FormerlySerializedAs("renderingPath")]
	[Obsolete("For data migration")]
	[SerializeField]
	internal int m_ObsoleteRenderingPath; //Field offset: 0xFC
	[FormerlySerializedAs("frameSettings")]
	[Obsolete("For data migration")]
	[SerializeField]
	internal ObsoleteFrameSettings m_ObsoleteFrameSettings; //Field offset: 0x100

	private static CameraSettings() { }

	public static CameraSettings From(HDCamera hdCamera) { }

	internal Hash128 GetHash() { }

	public static CameraSettings NewDefault() { }

}

