namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Lighting\\VolumetricLighting\\HDRenderPipeline.VolumetricLighting.cs", needAccessors = False, generateCBuffer = True)]
internal struct ShaderVariablesVolumetric
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_VBufferCoordToViewDirWS>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float, 32)]
	[HLSLArray(2, typeof(Matrix4x4))]
	public <_VBufferCoordToViewDirWS>e__FixedBuffer _VBufferCoordToViewDirWS; //Field offset: 0x0
	public float _VBufferUnitDepthTexelSpacing; //Field offset: 0x80
	public uint _NumVisibleLocalVolumetricFog; //Field offset: 0x84
	public float _CornetteShanksConstant; //Field offset: 0x88
	public uint _VBufferHistoryIsValid; //Field offset: 0x8C
	public Vector4 _VBufferSampleOffset; //Field offset: 0x90
	public float _VBufferVoxelSize; //Field offset: 0xA0
	public float _HaveToPad; //Field offset: 0xA4
	public float _OtherwiseTheBuffer; //Field offset: 0xA8
	public float _IsFilledWithGarbage; //Field offset: 0xAC
	public Vector4 _VBufferPrevViewportSize; //Field offset: 0xB0
	public Vector4 _VBufferHistoryViewportScale; //Field offset: 0xC0
	public Vector4 _VBufferHistoryViewportLimit; //Field offset: 0xD0
	public Vector4 _VBufferPrevDistanceEncodingParams; //Field offset: 0xE0
	public Vector4 _VBufferPrevDistanceDecodingParams; //Field offset: 0xF0
	public uint _NumTileBigTileX; //Field offset: 0x100
	public uint _NumTileBigTileY; //Field offset: 0x104
	public uint _Pad0_SVV; //Field offset: 0x108
	public uint _Pad1_SVV; //Field offset: 0x10C

}

