namespace UnityEngine.Rendering;

internal class GPUCopy
{
	private static readonly int _RectOffset; //Field offset: 0x0
	private static readonly int _Result1; //Field offset: 0x4
	private static readonly int _Source4; //Field offset: 0x8
	private static Int32[] _IntParams; //Field offset: 0x10
	private ComputeShader m_Shader; //Field offset: 0x10
	private int k_SampleKernel_xyzw2x_8; //Field offset: 0x18
	private int k_SampleKernel_xyzw2x_1; //Field offset: 0x1C

	private static GPUCopy() { }

	public GPUCopy(ComputeShader shader) { }

	private void SampleCopyChannel(CommandBuffer cmd, RectInt rect, int _source, RenderTargetIdentifier source, int _target, RenderTargetIdentifier target, int slices, int kernel8, int kernel1) { }

	public void SampleCopyChannel_xyzw2x(CommandBuffer cmd, RTHandle source, RTHandle target, RectInt rect) { }

}

