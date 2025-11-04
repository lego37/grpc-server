namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Debug\\DebugDisplay.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesDebugDisplay
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DebugAPVSubdivColors>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DebugRenderingLayersColors>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DebugViewMaterialArray>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float, 128)]
	[HLSLArray(32, typeof(Vector4))]
	public <_DebugRenderingLayersColors>e__FixedBuffer _DebugRenderingLayersColors; //Field offset: 0x0
	[FixedBuffer(typeof(uint, 44)]
	[HLSLArray(11, typeof(ShaderGenUInt4))]
	public <_DebugViewMaterialArray>e__FixedBuffer _DebugViewMaterialArray; //Field offset: 0x200
	[FixedBuffer(typeof(float, 28)]
	[HLSLArray(7, typeof(Vector4))]
	public <_DebugAPVSubdivColors>e__FixedBuffer _DebugAPVSubdivColors; //Field offset: 0x2B0
	public int _DebugLightingMode; //Field offset: 0x320
	public int _DebugLightLayersMask; //Field offset: 0x324
	public int _DebugShadowMapMode; //Field offset: 0x328
	public int _DebugMipMapMode; //Field offset: 0x32C
	public int _DebugFullScreenMode; //Field offset: 0x330
	public float _DebugTransparencyOverdrawWeight; //Field offset: 0x334
	public int _DebugMipMapModeTerrainTexture; //Field offset: 0x338
	public int _ColorPickerMode; //Field offset: 0x33C
	public Vector4 _DebugViewportSize; //Field offset: 0x340
	public Vector4 _DebugLightingAlbedo; //Field offset: 0x350
	public Vector4 _DebugLightingSmoothness; //Field offset: 0x360
	public Vector4 _DebugLightingNormal; //Field offset: 0x370
	public Vector4 _DebugLightingAmbientOcclusion; //Field offset: 0x380
	public Vector4 _DebugLightingSpecularColor; //Field offset: 0x390
	public Vector4 _DebugLightingEmissiveColor; //Field offset: 0x3A0
	public Vector4 _DebugLightingMaterialValidateHighColor; //Field offset: 0x3B0
	public Vector4 _DebugLightingMaterialValidateLowColor; //Field offset: 0x3C0
	public Vector4 _DebugLightingMaterialValidatePureMetalColor; //Field offset: 0x3D0
	public Vector4 _MousePixelCoord; //Field offset: 0x3E0
	public Vector4 _MouseClickPixelCoord; //Field offset: 0x3F0
	public int _MatcapMixAlbedo; //Field offset: 0x400
	public float _MatcapViewScale; //Field offset: 0x404
	public int _DebugSingleShadowIndex; //Field offset: 0x408
	public int _DebugIsLitShaderModeDeferred; //Field offset: 0x40C
	public int _DebugAOVOutput; //Field offset: 0x410
	public float _ShaderVariablesDebugDisplayPad0; //Field offset: 0x414
	public float _ShaderVariablesDebugDisplayPad1; //Field offset: 0x418
	public float _ShaderVariablesDebugDisplayPad2; //Field offset: 0x41C

}

