namespace UnityEngine.Rendering.HighDefinition;

internal class Eye : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1550, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Eye\\Eye.cs")]
	internal struct BSDFData
	{
		public uint materialFeatures; //Field offset: 0x0
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x4
		public Vector3 fresnel0; //Field offset: 0x10
		public float IOR; //Field offset: 0x1C
		public float ambientOcclusion; //Field offset: 0x20
		public float specularOcclusion; //Field offset: 0x24
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x28
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Diffuse Normal WS", "Diffuse Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 diffuseNormalWS; //Field offset: 0x34
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x40
		public float perceptualRoughness; //Field offset: 0x4C
		public Vector2 mask; //Field offset: 0x50
		public float irisPlaneOffset; //Field offset: 0x58
		public float irisRadius; //Field offset: 0x5C
		public float causticIntensity; //Field offset: 0x60
		public float causticBlend; //Field offset: 0x64
		public uint diffusionProfileIndex; //Field offset: 0x68
		public float subsurfaceMask; //Field offset: 0x6C
		public float roughness; //Field offset: 0x70

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Eye\\Eye.cs")]
	internal enum MaterialFeatureFlags
	{
		EyeCinematic = 1,
		EyeSubsurfaceScattering = 2,
		EyeCausticFromLUT = 4,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1500, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Eye\\Eye.cs")]
	internal struct SurfaceData
	{
		[SurfaceDataAttributes("Material Features", False, False, FieldPrecision::Default (2), False, null)]
		public uint materialFeatures; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 baseColor; //Field offset: 0x4
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x10
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Iris Normal", "Iris Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 irisNormalWS; //Field offset: 0x1C
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x28
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothness; //Field offset: 0x34
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float ambientOcclusion; //Field offset: 0x38
		[SurfaceDataAttributes("Specular Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float specularOcclusion; //Field offset: 0x3C
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("IOR", False, True, FieldPrecision::Default (2), False, null)]
		public float IOR; //Field offset: 0x40
		[SurfaceDataAttributes("Mask", False, True, FieldPrecision::Default (2), False, null)]
		public Vector2 mask; //Field offset: 0x44
		[SurfaceDataAttributes("Diffusion Profile Hash", False, False, FieldPrecision::Default (2), False, null)]
		public uint diffusionProfileHash; //Field offset: 0x4C
		[SurfaceDataAttributes("Subsurface Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float subsurfaceMask; //Field offset: 0x50
		[SurfaceDataAttributes("Iris Plane Offset", False, False, FieldPrecision::Default (2), False, null)]
		public float irisPlaneOffset; //Field offset: 0x54
		[SurfaceDataAttributes("Iris Radius", False, False, FieldPrecision::Default (2), False, null)]
		public float irisRadius; //Field offset: 0x58
		[SurfaceDataAttributes("Caustic intensity multiplier", False, False, FieldPrecision::Default (2), False, null)]
		public float causticIntensity; //Field offset: 0x5C
		[SurfaceDataAttributes("Blending factor between caustic and cinematic diffuse", False, False, FieldPrecision::Default (2), False, null)]
		public float causticBlend; //Field offset: 0x60

	}

	public static readonly int _PreIntegratedEyeCaustic; //Field offset: 0x0
	private Texture3D m_EyeCausticLUT; //Field offset: 0x18

	private static Eye() { }

	public Eye() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

