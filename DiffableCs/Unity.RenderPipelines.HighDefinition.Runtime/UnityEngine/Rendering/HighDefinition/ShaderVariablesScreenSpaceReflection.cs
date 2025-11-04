namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\ScreenSpaceLighting\\ShaderVariablesScreenSpaceReflection.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesScreenSpaceReflection
{
	public float _SsrThicknessScale; //Field offset: 0x0
	public float _SsrThicknessBias; //Field offset: 0x4
	public int _SsrStencilBit; //Field offset: 0x8
	public int _SsrIterLimit; //Field offset: 0xC
	public float _SsrRoughnessFadeEnd; //Field offset: 0x10
	public float _SsrRoughnessFadeRcpLength; //Field offset: 0x14
	public float _SsrRoughnessFadeEndTimesRcpLength; //Field offset: 0x18
	public float _SsrEdgeFadeRcpLength; //Field offset: 0x1C
	public int _SsrDepthPyramidMaxMip; //Field offset: 0x20
	public int _SsrColorPyramidMaxMip; //Field offset: 0x24
	public int _SsrReflectsSky; //Field offset: 0x28
	public float _SsrAccumulationAmount; //Field offset: 0x2C
	public float _SsrPBRSpeedRejection; //Field offset: 0x30
	public float _SsrPBRBias; //Field offset: 0x34
	public float _SsrPRBSpeedRejectionScalerFactor; //Field offset: 0x38
	public float _SsrPBRPad0; //Field offset: 0x3C

}

