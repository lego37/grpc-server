namespace UnityEngine.Rendering.HighDefinition;

internal class Builtin
{
	[GenerateHLSL(PackingRules::Exact (0), False, False, True, 100, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Builtin\\BuiltinData.cs")]
	internal struct BuiltinData
	{
		[MaterialSharedPropertyMapping(MaterialSharedProperty::Alpha (7))]
		[SurfaceDataAttributes("Opacity", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float opacity; //Field offset: 0x0
		[SurfaceDataAttributes("AlphaClipTreshold", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float alphaClipTreshold; //Field offset: 0x4
		[SurfaceDataAttributes("Baked Diffuse Lighting", False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 bakeDiffuseLighting; //Field offset: 0x8
		[SurfaceDataAttributes("Back Baked Diffuse Lighting", False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 backBakeDiffuseLighting; //Field offset: 0x14
		[SurfaceDataAttributes("Shadowmask 0", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float shadowMask0; //Field offset: 0x20
		[SurfaceDataAttributes("Shadowmask 1", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float shadowMask1; //Field offset: 0x24
		[SurfaceDataAttributes("Shadowmask 2", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float shadowMask2; //Field offset: 0x28
		[SurfaceDataAttributes("Shadowmask 3", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float shadowMask3; //Field offset: 0x2C
		[SurfaceDataAttributes("Emissive Color", False, False, FieldPrecision::Real (1), False, null)]
		public Vector3 emissiveColor; //Field offset: 0x30
		[SurfaceDataAttributes("Motion Vector", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector2 motionVector; //Field offset: 0x3C
		[SurfaceDataAttributes("Distortion", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector2 distortion; //Field offset: 0x44
		[SurfaceDataAttributes("Distortion Blur", False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public float distortionBlur; //Field offset: 0x4C
		[SurfaceDataAttributes("Is Lightmap", False, False, FieldPrecision::Default (2), False, null)]
		public uint isLightmap; //Field offset: 0x50
		[SurfaceDataAttributes("Rendering Layers", False, False, FieldPrecision::Default (2), False, null)]
		public uint renderingLayers; //Field offset: 0x54
		[SurfaceDataAttributes("Depth Offset", False, False, FieldPrecision::Default (2), False, null)]
		public float depthOffset; //Field offset: 0x58
		[SurfaceDataAttributes("VT Packed Feedback", False, False, FieldPrecision::Real (1), False, "defined(UNITY_VIRTUAL_TEXTURING)")]
		public Vector4 vtPackedFeedback; //Field offset: 0x5C

	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Builtin\\BuiltinData.cs")]
	internal struct LightTransportData
	{
		[SurfaceDataAttributes(null, False, True, FieldPrecision::Real (1), False, null)]
		public Vector3 diffuseColor; //Field offset: 0x0
		[SurfaceDataAttributes(null, False, False, FieldPrecision::Default (2), False, null, precision = FieldPrecision::Real (1))]
		public Vector3 emissiveColor; //Field offset: 0xC

	}


	public Builtin() { }

	public static GraphicsFormat GetDistortionBufferFormat() { }

	public static GraphicsFormat GetLightingBufferFormat() { }

	public static GraphicsFormat GetMotionVectorFormat() { }

	public static GraphicsFormat GetShadowMaskBufferFormat() { }

}

