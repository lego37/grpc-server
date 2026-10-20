namespace UnityEngine.Rendering.HighDefinition;

internal static class LayeredLitAPI
{
	private const string kLayerInfluenceMaskMap = "_LayerInfluenceMaskMap"; //Field offset: 0x0
	private const string kVertexColorMode = "_VertexColorMode"; //Field offset: 0x0
	private const string kUVBlendMask = "_UVBlendMask"; //Field offset: 0x0
	private const string kkUseMainLayerInfluence = "_UseMainLayerInfluence"; //Field offset: 0x0
	private const string kUseHeightBasedBlend = "_UseHeightBasedBlend"; //Field offset: 0x0
	private const string kObjectScaleAffectTile = "_ObjectScaleAffectTile"; //Field offset: 0x0
	private const string kOpacityAsDensity = "_OpacityAsDensity"; //Field offset: 0x0

	public static void SetupLayersMappingKeywords(Material material) { }

	internal static void ValidateMaterial(Material material) { }

}

