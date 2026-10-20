namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.high-definition-config@14.0.11\\Runtime\\ShaderConfig.cs")]
public class InternalLightCullingDefs
{
	public static int s_MaxNrBigTileLightsPlusOne; //Field offset: 0x0
	public static int s_LightListMaxCoarseEntries; //Field offset: 0x4
	public static int s_LightClusterMaxCoarseEntries; //Field offset: 0x8
	public static int s_LightDwordPerFptlTile; //Field offset: 0xC
	public static int s_LightClusterPackingCountBits; //Field offset: 0x10
	public static int s_LightClusterPackingCountMask; //Field offset: 0x14
	public static int s_LightClusterPackingOffsetBits; //Field offset: 0x18
	public static int s_LightClusterPackingOffsetMask; //Field offset: 0x1C

	private static InternalLightCullingDefs() { }

	public InternalLightCullingDefs() { }

}

