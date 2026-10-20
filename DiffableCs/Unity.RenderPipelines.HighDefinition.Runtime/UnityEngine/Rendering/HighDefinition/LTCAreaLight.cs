namespace UnityEngine.Rendering.HighDefinition;

internal class LTCAreaLight
{
	internal static Double[2] s_LtcMatrixData_GGX; //Field offset: 0x0
	internal const int k_LtcLUTMatrixDim = 3; //Field offset: 0x0
	internal const int k_LtcLUTResolution = 64; //Field offset: 0x0
	internal static Double[2] s_LtcMatrixData_BRDF_Charlie; //Field offset: 0x8
	internal static Double[2] s_LtcMatrixData_BRDF_CookTorrance; //Field offset: 0x10
	internal static Double[2] s_LtcMatrixData_BRDF_Disney; //Field offset: 0x18
	internal static Double[2] s_LtcMatrixData_BRDF_FabricLambert; //Field offset: 0x20
	internal static Double[2] s_LtcMatrixData_BRDF_GGX; //Field offset: 0x28
	internal static Double[2] s_LtcMatrixData_BRDF_KajiyaKayDiffuse; //Field offset: 0x30
	internal static Double[2] s_LtcMatrixData_BRDF_KajiyaKaySpecular; //Field offset: 0x38
	internal static Double[2] s_LtcMatrixData_BRDF_OrenNayar; //Field offset: 0x40
	internal static Double[2] s_LtcMatrixData_BRDF_Ward; //Field offset: 0x48
	private static LTCAreaLight s_Instance; //Field offset: 0x50
	private int m_refCounting; //Field offset: 0x10
	private Texture2DArray m_LtcData; //Field offset: 0x18

	internal static LTCAreaLight instance
	{
		internal get { } //Length: 301
	}

	private static LTCAreaLight() { }

	internal LTCAreaLight() { }

	internal void Bind(CommandBuffer cmd) { }

	internal void Build() { }

	internal void Cleanup() { }

	internal static LTCAreaLight get_instance() { }

	internal static IBRDF GetBRDFInterface(LTCLightingModel model) { }

	internal static void LoadLUT(Texture2DArray tex, int arrayElement, GraphicsFormat format, Double[2] LUTTransformInv) { }

}

