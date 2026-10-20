namespace UnityEngine.Rendering.HighDefinition;

[SkyUniqueID(1)]
[VolumeComponentMenuForRenderPipeline("Sky/HDRI Sky", new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(HDRenderPipeline)}])]
public class HDRISky : SkySettings, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__36_0(HDRISky s) { }

	}

	internal enum DistortionMode
	{
		None = 0,
		Procedural = 1,
		Flowmap = 2,
	}

	internal enum Version
	{
		Initial = 0,
		GlobalWind = 1,
	}

	protected static readonly MigrationDescription<Version, HDRISky> k_Migration; //Field offset: 0x0
	[Tooltip("Specify the cubemap HDRP uses to render the sky.")]
	public CubemapParameter hdriSky; //Field offset: 0x88
	[Tooltip("Distortion mode to simulate sky movement.\nIn Scene View, requires Always Refresh to be enabled.")]
	public VolumeParameter<DistortionMode> distortionMode; //Field offset: 0x90
	[Tooltip("Specify the flowmap HDRP uses for sky distortion (in LatLong layout).")]
	public Texture2DParameter flowmap; //Field offset: 0x98
	[Tooltip("Check this box if the flowmap covers only the upper part of the sky.")]
	public BoolParameter upperHemisphereOnly; //Field offset: 0xA0
	public WindOrientationParameter scrollOrientation; //Field offset: 0xA8
	public WindSpeedParameter scrollSpeed; //Field offset: 0xB0
	[AdditionalProperty]
	[Tooltip("Enable or disable the backplate.")]
	public BoolParameter enableBackplate; //Field offset: 0xB8
	[AdditionalProperty]
	[Tooltip("Backplate type.")]
	public BackplateTypeParameter backplateType; //Field offset: 0xC0
	[AdditionalProperty]
	[Tooltip("Define the ground level of the Backplate.")]
	public FloatParameter groundLevel; //Field offset: 0xC8
	[AdditionalProperty]
	[Tooltip("Extent of the Backplate (if circle only the X value is considered).")]
	public Vector2Parameter scale; //Field offset: 0xD0
	[AdditionalProperty]
	[Tooltip("Backplate's projection distance to varying the cubemap projection on the plate.")]
	public MinFloatParameter projectionDistance; //Field offset: 0xD8
	[AdditionalProperty]
	[Tooltip("Backplate rotation parameter for the geometry.")]
	public ClampedFloatParameter plateRotation; //Field offset: 0xE0
	[AdditionalProperty]
	[Tooltip("Backplate rotation parameter for the projected texture.")]
	public ClampedFloatParameter plateTexRotation; //Field offset: 0xE8
	[AdditionalProperty]
	[Tooltip("Backplate projection offset on the plane.")]
	public Vector2Parameter plateTexOffset; //Field offset: 0xF0
	[AdditionalProperty]
	[Tooltip("Backplate blend parameter to blend the edge of the backplate with the background.")]
	public ClampedFloatParameter blendAmount; //Field offset: 0xF8
	[AdditionalProperty]
	[Tooltip("Backplate Shadow Tint projected on the plane.")]
	public ColorParameter shadowTint; //Field offset: 0x100
	[AdditionalProperty]
	[Tooltip("Allow backplate to receive shadow from point light.")]
	public BoolParameter pointLightShadow; //Field offset: 0x108
	[AdditionalProperty]
	[Tooltip("Allow backplate to receive shadow from directional light.")]
	public BoolParameter dirLightShadow; //Field offset: 0x110
	[AdditionalProperty]
	[Tooltip("Allow backplate to receive shadow from Area light.")]
	public BoolParameter rectLightShadow; //Field offset: 0x118
	[SerializeField]
	private Version m_SkyVersion; //Field offset: 0x120
	[Obsolete("For Data Migration")]
	[SerializeField]
	public BoolParameter enableDistortion; //Field offset: 0x128
	[Obsolete("For Data Migration")]
	[SerializeField]
	public BoolParameter procedural; //Field offset: 0x130
	[Obsolete("For Data Migration")]
	[SerializeField]
	public ClampedFloatParameter scrollDirection; //Field offset: 0x138
	[FormerlySerializedAs("scrollSpeed")]
	[Obsolete("For Data Migration")]
	[SerializeField]
	private MinFloatParameter m_ObsoleteScrollSpeed; //Field offset: 0x140

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRISky.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static HDRISky() { }

	public HDRISky() { }

	private void Awake() { }

	public virtual int GetHashCode() { }

	public virtual Type GetSkyRendererType() { }

	protected virtual void OnEnable() { }

	public virtual bool SignificantlyDivergesFrom(SkySettings otherSettings) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRISky.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRISky.Version>.set_version(Version value) { }

}

