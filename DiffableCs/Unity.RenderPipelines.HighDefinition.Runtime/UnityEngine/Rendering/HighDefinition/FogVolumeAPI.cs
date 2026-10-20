namespace UnityEngine.Rendering.HighDefinition;

internal static class FogVolumeAPI
{
	internal static readonly string k_BlendModeProperty; //Field offset: 0x0
	internal static readonly string k_SrcColorBlendProperty; //Field offset: 0x8
	internal static readonly string k_DstColorBlendProperty; //Field offset: 0x10
	internal static readonly string k_SrcAlphaBlendProperty; //Field offset: 0x18
	internal static readonly string k_DstAlphaBlendProperty; //Field offset: 0x20
	internal static readonly string k_ColorBlendOpProperty; //Field offset: 0x28
	internal static readonly string k_AlphaBlendOpProperty; //Field offset: 0x30

	private static FogVolumeAPI() { }

	internal static void ComputeBlendParameters(LocalVolumetricFogBlendingMode mode, out BlendMode srcColorBlend, out BlendMode srcAlphaBlend, out BlendMode dstColorBlend, out BlendMode dstAlphaBlend, out BlendOp colorBlendOp, out BlendOp alphaBlendOp) { }

	internal static int GetPassIndexFromBlendingMode(LocalVolumetricFogBlendingMode mode) { }

	internal static void SetupFogVolumeBlendMode(Material material, LocalVolumetricFogBlendingMode mode) { }

	internal static void SetupFogVolumeKeywordsAndProperties(Material material) { }

}

