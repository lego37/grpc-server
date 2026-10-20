namespace UnityEngine.Rendering.HighDefinition;

internal class MipGenerator
{
	private RTHandle[] m_TempColorTargets; //Field offset: 0x10
	private RTHandle[] m_TempDownsamplePyramid; //Field offset: 0x18
	private ComputeShader m_DepthPyramidCS; //Field offset: 0x20
	private Shader m_ColorPyramidPS; //Field offset: 0x28
	private Material m_ColorPyramidPSMat; //Field offset: 0x30
	private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x38
	private int m_DepthDownsampleKernel; //Field offset: 0x40
	private Int32[] m_SrcOffset; //Field offset: 0x48
	private Int32[] m_DstOffset; //Field offset: 0x50

	private int tmpTargetCount
	{
		private get { } //Length: 80
	}

	public MipGenerator(HDRenderPipelineRuntimeResources defaultResources) { }

	private int get_tmpTargetCount() { }

	public void Release() { }

	public int RenderColorGaussianPyramid(CommandBuffer cmd, Vector2Int size, Texture source, RenderTexture destination) { }

	public void RenderMinDepthPyramid(CommandBuffer cmd, RenderTexture texture, PackedMipChainInfo info, bool mip1AlreadyComputed) { }

}

