namespace UnityEngine.Rendering;

internal class EncodeBC6H
{
	public static EncodeBC6H DefaultInstance; //Field offset: 0x0
	private static readonly int _Source; //Field offset: 0x8
	private static readonly int _Target; //Field offset: 0xC
	private static readonly int _MipIndex; //Field offset: 0x10
	private static readonly Int32[] __Tmp_RT; //Field offset: 0x18
	private readonly ComputeShader m_Shader; //Field offset: 0x10
	private readonly int m_KEncodeFastCubemapMip; //Field offset: 0x18

	private static EncodeBC6H() { }

	public EncodeBC6H(ComputeShader shader) { }

	public void EncodeFastCubemap(CommandBuffer cmb, RenderTargetIdentifier source, int sourceSize, RenderTargetIdentifier target, int fromMip, int toMip, int targetArrayIndex = 0) { }

}

