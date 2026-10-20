namespace UnityEngine.Rendering.HighDefinition;

internal class Fabric : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1350, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Fabric\\Fabric.cs")]
	internal struct BSDFData
	{
		public uint materialFeatures; //Field offset: 0x0
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x4
		public Vector3 fresnel0; //Field offset: 0x10
		public float ambientOcclusion; //Field offset: 0x1C
		public float specularOcclusion; //Field offset: 0x20
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x24
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x30
		public float perceptualRoughness; //Field offset: 0x3C
		public uint diffusionProfileIndex; //Field offset: 0x40
		public float subsurfaceMask; //Field offset: 0x44
		public float thickness; //Field offset: 0x48
		public bool useThickObjectMode; //Field offset: 0x4C
		public Vector3 transmittance; //Field offset: 0x50
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x5C
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 bitangentWS; //Field offset: 0x68
		public float roughnessT; //Field offset: 0x74
		public float roughnessB; //Field offset: 0x78
		public float anisotropy; //Field offset: 0x7C

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Fabric\\Fabric.cs")]
	internal enum MaterialFeatureFlags
	{
		FabricCottonWool = 1,
		FabricSubsurfaceScattering = 2,
		FabricTransmission = 4,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1300, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Fabric\\Fabric.cs")]
	internal struct SurfaceData
	{
		[SurfaceDataAttributes("Material Features", False, False, FieldPrecision::Default (2), False, null)]
		public uint materialFeatures; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 baseColor; //Field offset: 0x4
		[SurfaceDataAttributes("Specular Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float specularOcclusion; //Field offset: 0x10
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x14
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x20
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothness; //Field offset: 0x2C
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float ambientOcclusion; //Field offset: 0x30
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("Specular Tint", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 specularColor; //Field offset: 0x34
		[SurfaceDataAttributes("Diffusion Profile Hash", False, False, FieldPrecision::Default (2), False, null)]
		public uint diffusionProfileHash; //Field offset: 0x40
		[SurfaceDataAttributes("Subsurface Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float subsurfaceMask; //Field offset: 0x44
		[SurfaceDataAttributes("Transmission Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float transmissionMask; //Field offset: 0x48
		[SurfaceDataAttributes("Thickness", False, False, FieldPrecision::Default (2), False, null)]
		public float thickness; //Field offset: 0x4C
		[SurfaceDataAttributes("Tangent", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x50
		[SurfaceDataAttributes("Anisotropy", False, False, FieldPrecision::Default (2), False, null)]
		public float anisotropy; //Field offset: 0x5C

	}


	public Fabric() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

