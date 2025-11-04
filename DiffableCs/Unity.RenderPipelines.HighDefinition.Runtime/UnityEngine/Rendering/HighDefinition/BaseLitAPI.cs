namespace UnityEngine.Rendering.HighDefinition;

internal abstract class BaseLitAPI
{
	protected const string kWindEnabled = "_EnableWind"; //Field offset: 0x0

	protected BaseLitAPI() { }

	public static bool CompatibleWithExcludeFromTUAndAA(SurfaceType surfaceType, int renderQueue) { }

	public static bool CompatibleWithExcludeFromTUAndAA(Material material) { }

	public static void ComputeStencilProperties(bool receivesLighting, bool forwardOnly, bool receivesSSR, bool useSplitLighting, bool excludeFromTUAndAA, out int stencilRef, out int stencilWriteMask, out int stencilRefDepth, out int stencilWriteMaskDepth, out int stencilRefGBuffer, out int stencilWriteMaskGBuffer, out int stencilRefMV, out int stencilWriteMaskMV) { }

	public static DisplacementMode GetFilteredDisplacementMode(Material material) { }

	public static void SetupBaseLitKeywords(Material material) { }

	public static void SetupBaseLitMaterialPass(Material material) { }

	public static void SetupDisplacement(Material material, int layerCount = 1) { }

	public static void SetupStencil(Material material, bool receivesLighting, bool receivesSSR, bool useSplitLighting, bool excludeFromTUAndAA = false) { }

}

