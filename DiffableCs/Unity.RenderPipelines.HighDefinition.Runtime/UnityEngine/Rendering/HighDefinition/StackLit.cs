namespace UnityEngine.Rendering.HighDefinition;

internal class StackLit : RenderPipelineMaterial
{
	internal enum BaseParametrization
	{
		BaseMetallic = 0,
		SpecularColor = 1,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1150, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\StackLit\\StackLit.cs")]
	internal struct BSDFData
	{
		public uint materialFeatures; //Field offset: 0x0
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x4
		public Vector3 fresnel0; //Field offset: 0x10
		public float ambientOcclusion; //Field offset: 0x1C
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x20
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x2C
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Coat Normal", "Coat Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 coatNormalWS; //Field offset: 0x38
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Bent Normal", "Bent Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 bentNormalWS; //Field offset: 0x44
		public float perceptualRoughnessA; //Field offset: 0x50
		public float perceptualRoughnessB; //Field offset: 0x54
		public float lobeMix; //Field offset: 0x58
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x5C
		[SurfaceDataAttributes(null, True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 bitangentWS; //Field offset: 0x68
		public float roughnessAT; //Field offset: 0x74
		public float roughnessAB; //Field offset: 0x78
		public float roughnessBT; //Field offset: 0x7C
		public float roughnessBB; //Field offset: 0x80
		public float anisotropyA; //Field offset: 0x84
		public float anisotropyB; //Field offset: 0x88
		public float coatRoughness; //Field offset: 0x8C
		public float coatPerceptualRoughness; //Field offset: 0x90
		public float coatMask; //Field offset: 0x94
		public float coatIor; //Field offset: 0x98
		public float coatThickness; //Field offset: 0x9C
		public Vector3 coatExtinction; //Field offset: 0xA0
		public float iridescenceIor; //Field offset: 0xAC
		public float iridescenceThickness; //Field offset: 0xB0
		public float iridescenceMask; //Field offset: 0xB4
		public float iridescenceCoatFixupTIR; //Field offset: 0xB8
		public float iridescenceCoatFixupTIRClamp; //Field offset: 0xBC
		public uint diffusionProfileIndex; //Field offset: 0xC0
		public float subsurfaceMask; //Field offset: 0xC4
		public float thickness; //Field offset: 0xC8
		public bool useThickObjectMode; //Field offset: 0xCC
		public Vector3 transmittance; //Field offset: 0xD0
		public float specularOcclusionCustomInput; //Field offset: 0xDC
		public float soFixupVisibilityRatioThreshold; //Field offset: 0xE0
		public float soFixupStrengthFactor; //Field offset: 0xE4
		public float soFixupMaxAddedRoughness; //Field offset: 0xE8

	}

	internal enum DualSpecularLobeParametrization
	{
		Direct = 0,
		HazyGloss = 1,
	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\StackLit\\StackLit.cs")]
	internal enum MaterialFeatureFlags
	{
		StackLitStandard = 1,
		StackLitDualSpecularLobe = 2,
		StackLitAnisotropy = 4,
		StackLitCoat = 8,
		StackLitIridescence = 16,
		StackLitSubsurfaceScattering = 32,
		StackLitTransmission = 64,
		StackLitCoatNormalMap = 128,
		StackLitSpecularColor = 256,
		StackLitHazyGloss = 512,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1100, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\StackLit\\StackLit.cs")]
	internal struct SurfaceData
	{
		[SurfaceDataAttributes("Material Features", False, False, FieldPrecision::Default (2), False, null)]
		public uint materialFeatures; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 baseColor; //Field offset: 0x4
		[MaterialSharedPropertyMapping(MaterialSharedProperty::AmbientOcclusion (4))]
		[SurfaceDataAttributes("Ambient Occlusion", False, False, FieldPrecision::Default (2), False, null)]
		public float ambientOcclusion; //Field offset: 0x10
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Metal (5))]
		[SurfaceDataAttributes("Metallic", False, False, FieldPrecision::Default (2), False, null)]
		public float metallic; //Field offset: 0x14
		[SurfaceDataAttributes("Dielectric IOR", False, False, FieldPrecision::Default (2), False, null)]
		public float dielectricIor; //Field offset: 0x18
		[SurfaceDataAttributes("Use Profile IOR", False, False, FieldPrecision::Default (2), False, null)]
		public bool useProfileIor; //Field offset: 0x1C
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Specular (6))]
		[SurfaceDataAttributes("Specular Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 specularColor; //Field offset: 0x20
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 normalWS; //Field offset: 0x2C
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Geometric Normal", "Geometric Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 geomNormalWS; //Field offset: 0x38
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Coat Normal", "Coat Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 coatNormalWS; //Field offset: 0x44
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Bent Normal", "Bent Normal View Space"}], True, False, FieldPrecision::Default (2), False, null, checkIsNormalized = True)]
		public Vector3 bentNormalWS; //Field offset: 0x50
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness A", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothnessA; //Field offset: 0x5C
		[SurfaceDataAttributes("Smoothness B", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothnessB; //Field offset: 0x60
		[SurfaceDataAttributes("Lobe Mixing", False, False, FieldPrecision::Default (2), False, null)]
		public float lobeMix; //Field offset: 0x64
		[SurfaceDataAttributes("Haziness", False, False, FieldPrecision::Default (2), False, null)]
		public float haziness; //Field offset: 0x68
		[SurfaceDataAttributes("Haze Extent", False, False, FieldPrecision::Default (2), False, null)]
		public float hazeExtent; //Field offset: 0x6C
		[SurfaceDataAttributes("Hazy Gloss Max Dielectric f0 When Using Metallic Input", False, False, FieldPrecision::Default (2), False, null)]
		public float hazyGlossMaxDielectricF0; //Field offset: 0x70
		[SurfaceDataAttributes("Tangent", True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 tangentWS; //Field offset: 0x74
		[SurfaceDataAttributes("AnisotropyA", False, False, FieldPrecision::Default (2), False, null)]
		public float anisotropyA; //Field offset: 0x80
		[SurfaceDataAttributes("AnisotropyB", False, False, FieldPrecision::Default (2), False, null)]
		public float anisotropyB; //Field offset: 0x84
		[SurfaceDataAttributes("Iridescence Ior", False, False, FieldPrecision::Default (2), False, null)]
		public float iridescenceIor; //Field offset: 0x88
		[SurfaceDataAttributes("Iridescence Layer Thickness", False, False, FieldPrecision::Default (2), False, null)]
		public float iridescenceThickness; //Field offset: 0x8C
		[SurfaceDataAttributes("Iridescence Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float iridescenceMask; //Field offset: 0x90
		[SurfaceDataAttributes("Iridescence Coat Fixup TIR", False, False, FieldPrecision::Default (2), False, null)]
		public float iridescenceCoatFixupTIR; //Field offset: 0x94
		[SurfaceDataAttributes("Iridescence Coat Fixup TIR Clamp", False, False, FieldPrecision::Default (2), False, null)]
		public float iridescenceCoatFixupTIRClamp; //Field offset: 0x98
		[SurfaceDataAttributes("Coat Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float coatPerceptualSmoothness; //Field offset: 0x9C
		[SurfaceDataAttributes("Coat mask", False, False, FieldPrecision::Default (2), False, null)]
		public float coatMask; //Field offset: 0xA0
		[SurfaceDataAttributes("Coat IOR", False, False, FieldPrecision::Default (2), False, null)]
		public float coatIor; //Field offset: 0xA4
		[SurfaceDataAttributes("Coat Thickness", False, False, FieldPrecision::Default (2), False, null)]
		public float coatThickness; //Field offset: 0xA8
		[SurfaceDataAttributes("Coat Extinction Coefficient", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 coatExtinction; //Field offset: 0xAC
		[SurfaceDataAttributes("Diffusion Profile Hash", False, False, FieldPrecision::Default (2), False, null)]
		public uint diffusionProfileHash; //Field offset: 0xB8
		[SurfaceDataAttributes("Subsurface Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float subsurfaceMask; //Field offset: 0xBC
		[SurfaceDataAttributes("Transmission Mask", False, False, FieldPrecision::Default (2), False, null)]
		public float transmissionMask; //Field offset: 0xC0
		[SurfaceDataAttributes("Thickness", False, False, FieldPrecision::Default (2), False, null)]
		public float thickness; //Field offset: 0xC4
		[SurfaceDataAttributes("Specular Occlusion From Custom Input", False, False, FieldPrecision::Default (2), False, null)]
		public float specularOcclusionCustomInput; //Field offset: 0xC8
		[SurfaceDataAttributes("Specular Occlusion Fixup Visibility Ratio Threshold", False, False, FieldPrecision::Default (2), False, null)]
		public float soFixupVisibilityRatioThreshold; //Field offset: 0xCC
		[SurfaceDataAttributes("Specular Occlusion Fixup Strength", False, False, FieldPrecision::Default (2), False, null)]
		public float soFixupStrengthFactor; //Field offset: 0xD0
		[SurfaceDataAttributes("Specular Occlusion Fixup Max Added Roughness", False, False, FieldPrecision::Default (2), False, null)]
		public float soFixupMaxAddedRoughness; //Field offset: 0xD4

	}


	public StackLit() { }

	public virtual void Bind(CommandBuffer cmd) { }

	public virtual void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	public virtual void Cleanup() { }

	public virtual void RenderInit(CommandBuffer cmd) { }

}

