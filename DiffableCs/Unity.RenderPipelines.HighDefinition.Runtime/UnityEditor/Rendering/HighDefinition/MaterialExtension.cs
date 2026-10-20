namespace UnityEditor.Rendering.HighDefinition;

[Extension]
internal static class MaterialExtension
{

	[Extension]
	public static bool GetAddPrecomputedVelocity(Material material) { }

	[Extension]
	public static BlendMode GetBlendMode(Material material) { }

	[Extension]
	public static DisplacementMode GetFilteredDisplacementMode(Material material, DisplacementMode displacementMode) { }

	[Extension]
	public static int GetLayerCount(Material material) { }

	[Extension]
	public static MaterialId GetMaterialId(Material material) { }

	[Extension]
	public static CullMode GetOpaqueCullMode(Material material) { }

	[Extension]
	public static SurfaceType GetSurfaceType(Material material) { }

	[Extension]
	public static CullMode GetTransparentCullMode(Material material) { }

	[Extension]
	public static CompareFunction GetTransparentZTest(Material material) { }

	[Extension]
	public static bool GetTransparentZWrite(Material material) { }

	[Extension]
	public static bool GetZWrite(Material material) { }

	[Extension]
	public static bool HasPass(Material material, string pass) { }

	[Extension]
	public static void ResetMaterialCustomRenderQueue(Material material) { }

	[Extension]
	public static void UpdateEmissiveColorFromIntensityAndEmissiveColorLDR(Material material) { }

}

