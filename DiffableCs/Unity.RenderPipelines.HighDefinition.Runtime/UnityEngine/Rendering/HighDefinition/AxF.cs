namespace UnityEngine.Rendering.HighDefinition;

internal class AxF : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1250, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\AxF\\AxF.cs")]
	internal struct BSDFData
	{
		public float ambientOcclusion; //Field offset: 0x0
		public float specularOcclusion; //Field offset: 0x4
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x8
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x14
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 bitangentWS; //Field offset: 0x20
		public Vector3 diffuseColor; //Field offset: 0x2C
		public Vector3 specularColor; //Field offset: 0x38
		public Vector3 fresnel0; //Field offset: 0x44
		public float perceptualRoughness; //Field offset: 0x50
		public Vector3 roughness; //Field offset: 0x54
		public float height_mm; //Field offset: 0x60
		public Vector2 flakesUVZY; //Field offset: 0x64
		public Vector2 flakesUVXZ; //Field offset: 0x6C
		public Vector2 flakesUVXY; //Field offset: 0x74
		public float flakesMipLevelZY; //Field offset: 0x7C
		public float flakesMipLevelXZ; //Field offset: 0x80
		public float flakesMipLevelXY; //Field offset: 0x84
		public Vector3 flakesTriplanarWeights; //Field offset: 0x88
		public Vector2 flakesDdxZY; //Field offset: 0x94
		public Vector2 flakesDdyZY; //Field offset: 0x9C
		public Vector2 flakesDdxXZ; //Field offset: 0xA4
		public Vector2 flakesDdyXZ; //Field offset: 0xAC
		public Vector2 flakesDdxXY; //Field offset: 0xB4
		public Vector2 flakesDdyXY; //Field offset: 0xBC
		public Vector3 clearcoatColor; //Field offset: 0xC4
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 clearcoatNormalWS; //Field offset: 0xD0
		public float clearcoatIOR; //Field offset: 0xDC
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0xE0
		[SurfaceDataAttributes("View Direction", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 viewWS; //Field offset: 0xEC

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\AxF\\AxF.cs")]
	internal enum FeatureFlags
	{
		AxfAnisotropy = 1,
		AxfClearCoat = 2,
		AxfClearCoatRefraction = 4,
		AxfUseHeightMap = 8,
		AxfBRDFColorDiagonalClamp = 16,
		AxfHonorMinRoughness = 256,
		AxfHonorMinRoughnessCoat = 512,
		AxfDebugTest = 8388608,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1200, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\AxF\\AxF.cs")]
	internal struct SurfaceData
	{
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float perceptualSmoothness; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float ambientOcclusion; //Field offset: 0x4
		[SurfaceDataAttributes("Specular Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float specularOcclusion; //Field offset: 0x8
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0xC
		[SurfaceDataAttributes("Tangent", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x18
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Diffuse Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x24
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("Specular Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 specularColor; //Field offset: 0x30
		[SurfaceDataAttributes("Fresnel F0", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 fresnel0; //Field offset: 0x3C
		[SurfaceDataAttributes("Specular Lobe", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 specularLobe; //Field offset: 0x48
		[SurfaceDataAttributes("Height", False, False, FieldPrecision::Default (2), False, null)]
		public float height_mm; //Field offset: 0x54
		[SurfaceDataAttributes("Anisotropic Angle", False, False, FieldPrecision::Default (2), False, null)]
		public float anisotropyAngle; //Field offset: 0x58
		[SurfaceDataAttributes("Flakes UV (or PlanarZY)", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesUVZY; //Field offset: 0x5C
		[SurfaceDataAttributes("Flakes PlanarXZ", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesUVXZ; //Field offset: 0x64
		[SurfaceDataAttributes("Flakes PlanarXY", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesUVXY; //Field offset: 0x6C
		[SurfaceDataAttributes("Flakes Mip (and for PlanarZY)", False, False, FieldPrecision::Default (2), False, null)]
		public float flakesMipLevelZY; //Field offset: 0x74
		[SurfaceDataAttributes("Flakes Mip for PlanarXZ", False, False, FieldPrecision::Default (2), False, null)]
		public float flakesMipLevelXZ; //Field offset: 0x78
		[SurfaceDataAttributes("Flakes Mip for PlanarXY", False, False, FieldPrecision::Default (2), False, null)]
		public float flakesMipLevelXY; //Field offset: 0x7C
		[SurfaceDataAttributes("Flakes Triplanar Weights", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 flakesTriplanarWeights; //Field offset: 0x80
		[SurfaceDataAttributes("Flakes ddx (and for PlanarZY)", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdxZY; //Field offset: 0x8C
		[SurfaceDataAttributes("Flakes ddy (and for PlanarZY)", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdyZY; //Field offset: 0x94
		[SurfaceDataAttributes("Flakes ddx for PlanarXZ", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdxXZ; //Field offset: 0x9C
		[SurfaceDataAttributes("Flakes ddy for PlanarXZ", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdyXZ; //Field offset: 0xA4
		[SurfaceDataAttributes("Flakes ddx for PlanarXY", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdxXY; //Field offset: 0xAC
		[SurfaceDataAttributes("Flakes ddy for PlanarXY", False, False, FieldPrecision::Default (2), False, null)]
		public Vector2 flakesDdyXY; //Field offset: 0xB4
		[SurfaceDataAttributes("Clearcoat Color", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 clearcoatColor; //Field offset: 0xBC
		[SurfaceDataAttributes("Clearcoat Normal", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 clearcoatNormalWS; //Field offset: 0xC8
		[SurfaceDataAttributes("Clearcoat IOR", False, False, FieldPrecision::Default (2), False, null)]
		public float clearcoatIOR; //Field offset: 0xD4
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0xD8
		[SurfaceDataAttributes("View Direction", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 viewWS; //Field offset: 0xE4

	}

	public static readonly int _PreIntegratedFGD_Ward; //Field offset: 0x0
	public static readonly int _PreIntegratedFGD_CookTorrance; //Field offset: 0x4
	public static readonly int _AxFLtcData; //Field offset: 0x8
	private Texture2DArray m_LtcData; //Field offset: 0x18
	private Material m_preIntegratedFGDMaterial_Ward; //Field offset: 0x20
	private Material m_preIntegratedFGDMaterial_CookTorrance; //Field offset: 0x28
	private RenderTexture m_preIntegratedFGD_Ward; //Field offset: 0x30
	private RenderTexture m_preIntegratedFGD_CookTorrance; //Field offset: 0x38
	private bool m_precomputedFGDTablesAreInit; //Field offset: 0x40

	private static AxF() { }

	public AxF() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

