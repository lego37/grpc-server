namespace UnityEngine.Rendering.HighDefinition;

public struct ProbeSettings
{
	internal class CubeReflectionResolutionScalableSettingValue : ScalableSettingValue<CubeReflectionResolution>
	{

		public CubeReflectionResolutionScalableSettingValue() { }

	}

	internal struct Frustum
	{
		internal enum FOVMode
		{
			Fixed = 0,
			Viewer = 1,
			Automatic = 2,
		}

		[Obsolete("Since 2019.3, use Frustum.NewDefault() instead.")]
		public static readonly Frustum default; //Field offset: 0x0
		public FOVMode fieldOfViewMode; //Field offset: 0x0
		[Range(0, 179)]
		public float fixedValue; //Field offset: 0x4
		[Min(0)]
		public float automaticScale; //Field offset: 0x8
		[Min(0)]
		public float viewerScale; //Field offset: 0xC

		private static Frustum() { }

		public static Frustum NewDefault() { }

	}

	internal struct Lighting
	{
		[Obsolete("Since 2019.3, use Lighting.NewDefault() instead.")]
		public static readonly Lighting default; //Field offset: 0x0
		public float multiplier; //Field offset: 0x0
		[Range(0, 1)]
		public float weight; //Field offset: 0x4
		public LightLayerEnum lightLayer; //Field offset: 0x8
		public float fadeDistance; //Field offset: 0xC
		[Min(1E-06)]
		public float rangeCompressionFactor; //Field offset: 0x10

		private static Lighting() { }

		public static Lighting NewDefault() { }

	}

	internal enum Mode
	{
		Baked = 0,
		Realtime = 1,
		Custom = 2,
	}

	internal class PlanarReflectionAtlasResolutionScalableSettingValue : ScalableSettingValue<PlanarReflectionAtlasResolution>
	{

		public PlanarReflectionAtlasResolutionScalableSettingValue() { }

	}

	internal enum ProbeType
	{
		ReflectionProbe = 0,
		PlanarProbe = 1,
	}

	internal struct ProxySettings
	{
		[Obsolete("Since 2019.3, use ProxySettings.NewDefault() instead.")]
		public static readonly ProxySettings default; //Field offset: 0x0
		public bool useInfluenceVolumeAsProxyVolume; //Field offset: 0x0
		public Vector3 capturePositionProxySpace; //Field offset: 0x4
		public Quaternion captureRotationProxySpace; //Field offset: 0x10
		public Vector3 mirrorPositionProxySpace; //Field offset: 0x20
		public Quaternion mirrorRotationProxySpace; //Field offset: 0x2C

		private static ProxySettings() { }

		public static ProxySettings NewDefault() { }

	}

	internal enum RealtimeMode
	{
		EveryFrame = 0,
		OnEnable = 1,
		OnDemand = 2,
	}

	internal const CubeReflectionResolution k_DefaultCubeResolution = 128; //Field offset: 0x0
	[Obsolete("Since 2019.3, use ProbeSettings.NewDefault() instead.")]
	public static ProbeSettings default; //Field offset: 0x0
	public Frustum frustum; //Field offset: 0x0
	public ProbeType type; //Field offset: 0x10
	public Mode mode; //Field offset: 0x14
	public RealtimeMode realtimeMode; //Field offset: 0x18
	public bool timeSlicing; //Field offset: 0x1C
	public Lighting lighting; //Field offset: 0x20
	public InfluenceVolume influence; //Field offset: 0x38
	public ProxyVolume proxy; //Field offset: 0x40
	public ProxySettings proxySettings; //Field offset: 0x48
	public PlanarReflectionAtlasResolutionScalableSettingValue resolutionScalable; //Field offset: 0x88
	[SerializeField]
	internal PlanarReflectionAtlasResolution resolution; //Field offset: 0x90
	[SerializeField]
	public CubeReflectionResolutionScalableSettingValue cubeResolution; //Field offset: 0x98
	[FormerlySerializedAs("camera")]
	public CameraSettings cameraSettings; //Field offset: 0xA0
	public bool roughReflections; //Field offset: 0x1A8
	public bool distanceBasedRoughness; //Field offset: 0x1A9

	private static ProbeSettings() { }

	public Hash128 ComputeHash() { }

	public static ProbeSettings NewDefault() { }

}

