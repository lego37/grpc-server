namespace UnityEngine.Rendering.HighDefinition;

internal class Water : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1650, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Water\\Water.cs")]
	internal struct BSDFData
	{
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x0
		public Vector3 fresnel0; //Field offset: 0xC
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), True, null)]
		public Vector3 normalWS; //Field offset: 0x18
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Low Frequency Normal WS", "Low Frequency Normal View Space"}], True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 lowFrequencyNormalWS; //Field offset: 0x24
		public float perceptualRoughness; //Field offset: 0x30
		public float roughness; //Field offset: 0x34
		public float caustics; //Field offset: 0x38
		public float foam; //Field offset: 0x3C
		public float tipThickness; //Field offset: 0x40
		public uint surfaceIndex; //Field offset: 0x44

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Water\\Water.cs")]
	internal enum MaterialFeatureFlags
	{
		WaterStandard = 1,
		WaterCinematic = 2,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 1600, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Water\\Water.cs")]
	internal struct SurfaceData
	{
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 baseColor; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal WS", "Normal View Space"}], True, False, FieldPrecision::Default (2), True, null)]
		public Vector3 normalWS; //Field offset: 0xC
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Low Frequency Normal WS", "Low Frequency Normal View Space"}], True, False, FieldPrecision::Default (2), True, null)]
		public Vector3 lowFrequencyNormalWS; //Field offset: 0x18
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Smoothness (3))]
		[SurfaceDataAttributes("Smoothness", False, False, FieldPrecision::Default (2), False, null)]
		public float perceptualSmoothness; //Field offset: 0x24
		[SurfaceDataAttributes("Foam", False, False, FieldPrecision::Default (2), False, null)]
		public float foam; //Field offset: 0x28
		public float tipThickness; //Field offset: 0x2C
		[SurfaceDataAttributes("Caustics", False, False, FieldPrecision::Default (2), False, null)]
		public float caustics; //Field offset: 0x30

	}


	public Water() { }

}

