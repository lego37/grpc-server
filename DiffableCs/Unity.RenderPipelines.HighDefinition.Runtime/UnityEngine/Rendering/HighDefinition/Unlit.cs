namespace UnityEngine.Rendering.HighDefinition;

internal class Unlit : RenderPipelineMaterial
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 350, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Unlit\\Unlit.cs")]
	internal struct BSDFData
	{
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 color; //Field offset: 0x0

	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 300, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Unlit\\Unlit.cs")]
	internal struct SurfaceData
	{
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Albedo (1))]
		[SurfaceDataAttributes("Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector3 color; //Field offset: 0x0
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Normal (2))]
		[SurfaceDataAttributes(new IL2CPP_TYPE_STRING[] {"Normal", "Normal View Space"}], True, False, FieldPrecision::Default (2), False, null)]
		public Vector3 normalWS; //Field offset: 0xC
		[SurfaceDataAttributes("Shadow Tint", False, True, FieldPrecision::Default (2), False, "defined(_ENABLE_SHADOW_MATTE) && (SHADERPASS == SHADERPASS_PATH_TRACING)")]
		public Vector4 shadowTint; //Field offset: 0x18

	}


	public Unlit() { }

}

