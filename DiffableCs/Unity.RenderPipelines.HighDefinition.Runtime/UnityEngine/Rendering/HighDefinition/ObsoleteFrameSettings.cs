namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("FrameSettings overriding {overrides.ToString(\"X\")}")]
[Obsolete("For data migration")]
internal class ObsoleteFrameSettings
{
	public ObsoleteFrameSettingsOverrides overrides; //Field offset: 0x10
	public bool enableShadow; //Field offset: 0x14
	public bool enableContactShadows; //Field offset: 0x15
	public bool enableShadowMask; //Field offset: 0x16
	public bool enableSSR; //Field offset: 0x17
	public bool enableSSAO; //Field offset: 0x18
	public bool enableSubsurfaceScattering; //Field offset: 0x19
	public bool enableTransmission; //Field offset: 0x1A
	public bool enableAtmosphericScattering; //Field offset: 0x1B
	public bool enableVolumetrics; //Field offset: 0x1C
	public bool enableReprojectionForVolumetrics; //Field offset: 0x1D
	public bool enableLightLayers; //Field offset: 0x1E
	public bool enableExposureControl; //Field offset: 0x1F
	public float diffuseGlobalDimmer; //Field offset: 0x20
	public float specularGlobalDimmer; //Field offset: 0x24
	public ObsoleteLitShaderMode shaderLitMode; //Field offset: 0x28
	public bool enableDepthPrepassWithDeferredRendering; //Field offset: 0x2C
	public bool enableTransparentPrepass; //Field offset: 0x2D
	public bool enableMotionVectors; //Field offset: 0x2E
	public bool enableObjectMotionVectors; //Field offset: 0x2F
	[FormerlySerializedAs("enableDBuffer")]
	public bool enableDecals; //Field offset: 0x30
	public bool enableRoughRefraction; //Field offset: 0x31
	public bool enableTransparentPostpass; //Field offset: 0x32
	public bool enableDistortion; //Field offset: 0x33
	public bool enablePostprocess; //Field offset: 0x34
	public bool enableOpaqueObjects; //Field offset: 0x35
	public bool enableTransparentObjects; //Field offset: 0x36
	public bool enableRealtimePlanarReflection; //Field offset: 0x37
	public bool enableMSAA; //Field offset: 0x38
	public bool enableAsyncCompute; //Field offset: 0x39
	public bool runLightListAsync; //Field offset: 0x3A
	public bool runSSRAsync; //Field offset: 0x3B
	public bool runSSAOAsync; //Field offset: 0x3C
	public bool runContactShadowsAsync; //Field offset: 0x3D
	public bool runVolumeVoxelizationAsync; //Field offset: 0x3E
	public ObsoleteLightLoopSettings lightLoopSettings; //Field offset: 0x40

	public ObsoleteFrameSettings() { }

}

