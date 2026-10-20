namespace UnityEngine.Rendering.HighDefinition;

internal class Decal
{
	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Decal\\Decal.cs")]
	internal enum DBufferMaterial
	{
		Count = 4,
	}

	[GenerateHLSL(PackingRules::Exact (0), False, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\Decal\\Decal.cs")]
	internal struct DecalSurfaceData
	{
		[SurfaceDataAttributes("Base Color", False, True, FieldPrecision::Default (2), False, null)]
		public Vector4 baseColor; //Field offset: 0x0
		[SurfaceDataAttributes("Normal", True, False, FieldPrecision::Default (2), False, null)]
		public Vector4 normalWS; //Field offset: 0x10
		[SurfaceDataAttributes("Mask", True, False, FieldPrecision::Default (2), False, null)]
		public Vector4 mask; //Field offset: 0x20
		[SurfaceDataAttributes("Emissive", False, False, FieldPrecision::Default (2), False, null)]
		public Vector3 emissive; //Field offset: 0x30
		[SurfaceDataAttributes("AOSBlend", True, False, FieldPrecision::Default (2), False, null)]
		public Vector2 MAOSBlend; //Field offset: 0x3C

	}

	private static GraphicsFormat[] m_RTFormat; //Field offset: 0x0
	private static GraphicsFormat[] m_RTFormatHP; //Field offset: 0x8

	private static Decal() { }

	public Decal() { }

	public static int GetMaterialDBufferCount() { }

	public static void GetMaterialDBufferDescription(out GraphicsFormat[] RTFormat) { }

}

