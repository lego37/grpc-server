namespace Uncapped;

public class UiBloom
{
	private static readonly int ThresholdId; //Field offset: 0x0
	private const int GuardBandSize = 4; //Field offset: 0x0
	private const float Softness = 0,5; //Field offset: 0x0
	private static readonly int BloomTexId; //Field offset: 0x4
	private static readonly int IntensityId; //Field offset: 0x8
	private static readonly int InputTextureId; //Field offset: 0xC
	private static readonly int OutputTextureId; //Field offset: 0x10
	private static readonly int TexelSizeId; //Field offset: 0x14
	private static readonly int InputLowTextureId; //Field offset: 0x18
	private static readonly int InputHighTextureId; //Field offset: 0x1C
	private static readonly int ParamsId; //Field offset: 0x20
	private static readonly int BloomBicubicParamsId; //Field offset: 0x24
	private static readonly int BloomThresholdId; //Field offset: 0x28
	private UiBloomParameters _parameters; //Field offset: 0x10
	private List<RTHandle> _downSampleMips; //Field offset: 0x18
	private List<RTHandle> _upSampleMips; //Field offset: 0x20
	private int _iterations; //Field offset: 0x28
	private int _prefilterKernel; //Field offset: 0x2C
	private int _blurKernel; //Field offset: 0x30
	private int _downSampleKernel; //Field offset: 0x34
	private int _upSampleKernel; //Field offset: 0x38

	private static UiBloom() { }

	public UiBloom() { }

	public void AllocateTargets() { }

	private Vector2Int ComputeEffectiveDestSize(RTHandle dest) { }

	private void DispatchWithGuardBands(CommandBuffer cmd, ComputeShader shader, int kernelId, in Vector2Int size, RTHandle sourceRT) { }

	private Vector4 GetBloomThresholdParams(float threshold) { }

	public void Init(UiBloomParameters parameters) { }

	public void ReleaseTargets() { }

	public void Render(CommandBuffer cmd, RTHandle source, RTHandle destination) { }

}

