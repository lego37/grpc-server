namespace UnityEngine.Rendering.HighDefinition;

internal class Lit : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1050, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Lit\\Lit.cs")]
	internal struct BSDFData
	{
		public uint materialFeatures; //Field offset: 0x0
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x4
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector3 fresnel0; //Field offset: 0x10
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float ambientOcclusion; //Field offset: 0x1C
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float specularOcclusion; //Field offset: 0x20
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), True, null)]
		public Vector3 normalWS; //Field offset: 0x24
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float perceptualRoughness; //Field offset: 0x30
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float coatMask; //Field offset: 0x34
		public uint diffusionProfileIndex; //Field offset: 0x38
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float subsurfaceMask; //Field offset: 0x3C
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float thickness; //Field offset: 0x40
		public bool useThickObjectMode; //Field offset: 0x44
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector3 transmittance; //Field offset: 0x48
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x54
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 bitangentWS; //Field offset: 0x60
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float roughnessT; //Field offset: 0x6C
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float roughnessB; //Field offset: 0x70
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float anisotropy; //Field offset: 0x74
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float iridescenceThickness; //Field offset: 0x78
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float iridescenceMask; //Field offset: 0x7C
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float coatRoughness; //Field offset: 0x80
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1), checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x84
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float ior; //Field offset: 0x90
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector3 absorptionCoefficient; //Field offset: 0x94
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float transmittanceMask; //Field offset: 0xA0

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Lit\\Lit.cs")]
	internal enum MaterialFeatureFlags
	{
		LitStandard = 1,
		LitSpecularColor = 2,
		LitSubsurfaceScattering = 4,
		LitTransmission = 8,
		LitAnisotropy = 16,
		LitIridescence = 32,
		LitClearCoat = 64,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1000, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Lit\\Lit.cs")]
	internal struct SurfaceData
	{
		[SurfaceDataAttributes("Material Features", False, False, FieldPrecision::Default (2), False, null)]
		public uint materialFeatures; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 baseColor; //Field offset: 0x4
		[SurfaceDataAttributes("Specular Occlusion", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float specularOcclusion; //Field offset: 0x10
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x14
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float perceptualSmoothness; //Field offset: 0x20
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float ambientOcclusion; //Field offset: 0x24
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Metal (5))]
		[SurfaceDataAttributes("Metallic", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float metallic; //Field offset: 0x28
		[SurfaceDataAttributes("Coat mask", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float coatMask; //Field offset: 0x2C
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("Specular Color", False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 specularColor; //Field offset: 0x30
		[SurfaceDataAttributes("Diffusion Profile Hash", False, False, FieldPrecision::Default (2), False, null)]
		public uint diffusionProfileHash; //Field offset: 0x3C
		[SurfaceDataAttributes("Subsurface Mask", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float subsurfaceMask; //Field offset: 0x40
		[SurfaceDataAttributes("Transmission Mask", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float transmissionMask; //Field offset: 0x44
		[SurfaceDataAttributes("Thickness", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float thickness; //Field offset: 0x48
		[SurfaceDataAttributes("Tangent", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x4C
		[SurfaceDataAttributes("Anisotropy", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float anisotropy; //Field offset: 0x58
		[SurfaceDataAttributes("Iridescence Layer Thickness", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float iridescenceThickness; //Field offset: 0x5C
		[SurfaceDataAttributes("Iridescence Mask", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float iridescenceMask; //Field offset: 0x60
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1), checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x64
		[SurfaceDataAttributes("Index of refraction", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float ior; //Field offset: 0x70
		[SurfaceDataAttributes("Transmittance Color", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector3 transmittanceColor; //Field offset: 0x74
		[SurfaceDataAttributes("Transmittance Absorption Distance", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float atDistance; //Field offset: 0x80
		[SurfaceDataAttributes("Transmittance Mask", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float transmittanceMask; //Field offset: 0x84

	}


	public Lit() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual bool IsDefferedMaterial() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

