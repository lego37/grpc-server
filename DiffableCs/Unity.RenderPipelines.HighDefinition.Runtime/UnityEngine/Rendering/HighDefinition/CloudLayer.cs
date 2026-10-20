namespace UnityEngine.Rendering.HighDefinition;

[CloudUniqueID(1)]
[VolumeComponentMenuForRenderPipeline("Sky/Cloud Layer", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class CloudLayer : CloudSettings
{
	internal class CloudMap
	{
		internal static Texture s_DefaultTexture; //Field offset: 0x0
		[Tooltip("Specify the texture HDRP uses to render the clouds (in LatLong layout).")]
		public Texture2DParameter cloudMap; //Field offset: 0x10
		[Tooltip("Opacity multiplier for the red channel.")]
		public ClampedFloatParameter opacityR; //Field offset: 0x18
		[Tooltip("Opacity multiplier for the green channel.")]
		public ClampedFloatParameter opacityG; //Field offset: 0x20
		[Tooltip("Opacity multiplier for the blue channel.")]
		public ClampedFloatParameter opacityB; //Field offset: 0x28
		[Tooltip("Opacity multiplier for the alpha channel.")]
		public ClampedFloatParameter opacityA; //Field offset: 0x30
		[Tooltip("Altitude of the bottom of the cloud layer in meters.")]
		public MinFloatParameter altitude; //Field offset: 0x38
		[Tooltip("Sets the rotation of the clouds (in degrees).")]
		public ClampedFloatParameter rotation; //Field offset: 0x40
		[Tooltip("Specifies the color HDRP uses to tint the clouds.")]
		public ColorParameter tint; //Field offset: 0x48
		[InspectorName("Exposure Compensation")]
		[Tooltip("Sets the exposure compensation of the clouds in EV.")]
		public FloatParameter exposure; //Field offset: 0x50
		[InspectorName("Wind")]
		[Tooltip("Distortion mode used to simulate cloud movement.\nIn Scene View, requires Always Refresh to be enabled.")]
		public VolumeParameter<CloudDistortionMode> distortionMode; //Field offset: 0x58
		[InspectorName("Orientation")]
		[Tooltip("Controls the orientation of the wind relative to the X world vector.\nThis value can be relative to the Global Wind Orientation defined in the Visual Environment.")]
		public WindOrientationParameter scrollOrientation; //Field offset: 0x60
		[InspectorName("Speed")]
		[Tooltip("Sets the wind speed in kilometers per hour.\nThis value can be relative to the Global Wind Speed defined in the Visual Environment.")]
		public WindSpeedParameter scrollSpeed; //Field offset: 0x68
		[Tooltip("Specify the flowmap HDRP uses for cloud distortion (in LatLong layout).")]
		public Texture2DParameter flowmap; //Field offset: 0x70
		[InspectorName("Raymarching")]
		[Tooltip("Simulates cloud self-shadowing using raymarching.")]
		public BoolParameter lighting; //Field offset: 0x78
		[Tooltip("Number of raymarching steps.")]
		public ClampedIntParameter steps; //Field offset: 0x80
		[InspectorName("Density")]
		[Tooltip("Density of the cloud layer.")]
		public ClampedFloatParameter thickness; //Field offset: 0x88
		[Tooltip("Controls the influence of the ambient probe on the cloud layer volume. A lower value will suppress the ambient light and produce darker clouds overall.")]
		public ClampedFloatParameter ambientProbeDimmer; //Field offset: 0x90
		[Tooltip("Projects a portion of the clouds around the sun light to simulate cloud shadows. This will override the cookie of your directional light.")]
		public BoolParameter castShadows; //Field offset: 0x98
		internal float scrollFactor; //Field offset: 0xA0

		internal Color Color
		{
			internal get { } //Length: 267
		}

		internal int NumSteps
		{
			internal get { } //Length: 91
		}

		internal Vector4 Opacities
		{
			internal get { } //Length: 217
		}

		public CloudMap() { }

		internal Color get_Color() { }

		internal int get_NumSteps() { }

		internal Vector4 get_Opacities() { }

		internal int GetBakingHashCode() { }

		internal ValueTuple<Vector4, Vector4> GetBakingParameters() { }

		public virtual int GetHashCode() { }

		internal Vector4 GetRenderingParameters(HDCamera camera) { }

	}

	[Tooltip("Controls the global opacity of the cloud layer.")]
	public ClampedFloatParameter opacity; //Field offset: 0x38
	[AdditionalProperty]
	[Tooltip("Check this box if the cloud layer covers only the upper part of the sky.")]
	public BoolParameter upperHemisphereOnly; //Field offset: 0x40
	public VolumeParameter<CloudMapMode> layers; //Field offset: 0x48
	[AdditionalProperty]
	[Tooltip("Specifies the resolution of the texture HDRP uses to represent the clouds.")]
	public CloudLayerEnumParameter<CloudResolution> resolution; //Field offset: 0x50
	[Header("Cloud Shadows")]
	[Tooltip("Controls the opacity of the cloud shadows.")]
	public MinFloatParameter shadowMultiplier; //Field offset: 0x58
	[Tooltip("Controls the tint of the cloud shadows.")]
	public ColorParameter shadowTint; //Field offset: 0x60
	[AdditionalProperty]
	[Tooltip("Specifies the resolution of the texture HDRP uses to represent the cloud shadows.")]
	public CloudLayerEnumParameter<CloudShadowsResolution> shadowResolution; //Field offset: 0x68
	[Tooltip("Specifies the size of the projected shadows.")]
	public MinFloatParameter shadowSize; //Field offset: 0x70
	public CloudMap layerA; //Field offset: 0x78
	public CloudMap layerB; //Field offset: 0x80

	internal bool CastShadows
	{
		internal get { } //Length: 160
	}

	internal int NumLayers
	{
		internal get { } //Length: 73
	}

	public CloudLayer() { }

	private Vector3Int CastToInt3(Vector3 vec) { }

	internal bool get_CastShadows() { }

	internal int get_NumLayers() { }

	internal int GetBakingHashCode(Light sunLight) { }

	public virtual Type GetCloudRendererType() { }

	public virtual int GetHashCode() { }

	private static void Init() { }

}

