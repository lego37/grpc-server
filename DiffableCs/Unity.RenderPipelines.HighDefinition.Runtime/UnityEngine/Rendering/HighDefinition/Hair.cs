namespace UnityEngine.Rendering.HighDefinition;

internal class Hair : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1450, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Hair\\Hair.cs")]
	internal struct BSDFData
	{
		public uint materialFeatures; //Field offset: 0x0
		public float ambientOcclusion; //Field offset: 0x4
		public float specularOcclusion; //Field offset: 0x8
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0xC
		public Vector3 fresnel0; //Field offset: 0x18
		public Vector3 specularTint; //Field offset: 0x24
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x30
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x3C
		public float perceptualRoughness; //Field offset: 0x48
		public Vector3 transmittance; //Field offset: 0x4C
		public float rimTransmissionIntensity; //Field offset: 0x58
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 hairStrandDirectionWS; //Field offset: 0x5C
		public float anisotropy; //Field offset: 0x68
		public Vector3 tangentWS; //Field offset: 0x6C
		public Vector3 bitangentWS; //Field offset: 0x78
		public float roughnessT; //Field offset: 0x84
		public float roughnessB; //Field offset: 0x88
		public float h; //Field offset: 0x8C
		public float secondaryPerceptualRoughness; //Field offset: 0x90
		public Vector3 secondarySpecularTint; //Field offset: 0x94
		public float specularExponent; //Field offset: 0xA0
		public float secondarySpecularExponent; //Field offset: 0xA4
		public float specularShift; //Field offset: 0xA8
		public float secondarySpecularShift; //Field offset: 0xAC
		public Vector3 absorption; //Field offset: 0xB0
		public float lightPathLength; //Field offset: 0xBC
		public float cuticleAngle; //Field offset: 0xC0
		public float cuticleAngleR; //Field offset: 0xC4
		public float cuticleAngleTT; //Field offset: 0xC8
		public float cuticleAngleTRT; //Field offset: 0xCC
		public float roughnessR; //Field offset: 0xD0
		public float roughnessTT; //Field offset: 0xD4
		public float roughnessTRT; //Field offset: 0xD8
		public float perceptualRoughnessRadial; //Field offset: 0xDC
		public Vector3 distributionNormalizationFactor; //Field offset: 0xE0
		public Vector4 strandCountProbe; //Field offset: 0xEC
		public float strandShadowBias; //Field offset: 0xFC
		public float splineVisibility; //Field offset: 0x100

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Hair\\Hair.cs")]
	internal enum MaterialFeatureFlags
	{
		HairKajiyaKay = 1,
		HairMarschner = 2,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1400, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Hair\\Hair.cs")]
	internal struct SurfaceData
	{
		[SurfaceDataAttributes("Material Features", False, False, FieldPrecision::Default (2), False, null)]
		public uint materialFeatures; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float ambientOcclusion; //Field offset: 0x4
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Diffuse", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x8
		[SurfaceDataAttributes("Specular Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float specularOcclusion; //Field offset: 0x14
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x18
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x24
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothness; //Field offset: 0x30
		[SurfaceDataAttributes("Transmittance", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 transmittance; //Field offset: 0x34
		[SurfaceDataAttributes("Rim Transmission Intensity", False, False, FieldPrecision::Default (2), False, null)]
		public float rimTransmissionIntensity; //Field offset: 0x40
		[SurfaceDataAttributes("Hair Strand Direction", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 hairStrandDirectionWS; //Field offset: 0x44
		[SurfaceDataAttributes("Secondary Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float secondaryPerceptualSmoothness; //Field offset: 0x50
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("Specular Tint", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 specularTint; //Field offset: 0x54
		[SurfaceDataAttributes("Secondary Specular Tint", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 secondarySpecularTint; //Field offset: 0x60
		[SurfaceDataAttributes("Specular Shift", False, False, FieldPrecision::Default (2), False, null)]
		public float specularShift; //Field offset: 0x6C
		[SurfaceDataAttributes("Secondary Specular Shift", False, False, FieldPrecision::Default (2), False, null)]
		public float secondarySpecularShift; //Field offset: 0x70
		[SurfaceDataAttributes("Absorption Coefficient", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 absorption; //Field offset: 0x74
		[SurfaceDataAttributes("Eumelanin", False, False, FieldPrecision::Default (2), False, null)]
		public float eumelanin; //Field offset: 0x80
		[SurfaceDataAttributes("Pheomelanin", False, False, FieldPrecision::Default (2), False, null)]
		public float pheomelanin; //Field offset: 0x84
		[SurfaceDataAttributes("Azimuthal Roughness", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualRadialSmoothness; //Field offset: 0x88
		[SurfaceDataAttributes("Cuticle Angle", False, False, FieldPrecision::Default (2), False, null)]
		public float cuticleAngle; //Field offset: 0x8C
		[SurfaceDataAttributes("Strand Count Probe", False, False, FieldPrecision::Default (2), False, null)]
		public Vector4 strandCountProbe; //Field offset: 0x90
		[SurfaceDataAttributes("Strand Shadow Bias", False, False, FieldPrecision::Default (2), False, null)]
		public float strandShadowBias; //Field offset: 0xA0

	}

	private const int m_Dim = 64; //Field offset: 0x0
	public static readonly int _PreIntegratedHairFiberScatteringUAV; //Field offset: 0x0
	public static readonly int _PreIntegratedHairFiberScattering; //Field offset: 0x4
	public static readonly int _PreIntegratedAverageHairFiberScatteringUAV; //Field offset: 0x8
	public static readonly int _PreIntegratedAverageHairFiberScattering; //Field offset: 0xC
	private ComputeShader m_PreIntegratedFiberScatteringCS; //Field offset: 0x18
	private RenderTexture m_PreIntegratedFiberScatteringLUT; //Field offset: 0x20
	private bool m_PreIntegratedFiberScatteringIsInit; //Field offset: 0x28
	private RenderTexture m_PreIntegratedFiberAverageScatteringLUT; //Field offset: 0x30
	private bool m_PreIntegratedFiberAverageScatteringIsInit; //Field offset: 0x38

	private static Hair() { }

	public Hair() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

