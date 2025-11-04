namespace UnityEngine.Rendering.HighDefinition.Compositor;

[HideInInspector]
internal class CustomClear : CustomPass
{
	private enum PassType
	{
		ClearColorAndStencil = 0,
		DrawTextureAndClearStencil = 1,
	}

	public class ShaderIDs
	{
		public static readonly int k_BlitScaleBiasRt; //Field offset: 0x0
		public static readonly int k_BlitScaleBias; //Field offset: 0x4
		public static readonly int k_BlitTexture; //Field offset: 0x8
		public static readonly int k_ClearAlpha; //Field offset: 0xC

		private static ShaderIDs() { }

		public ShaderIDs() { }

	}

	private Material m_FullscreenPassMaterial; //Field offset: 0x90

	public CustomClear() { }

	protected virtual void Cleanup() { }

	protected virtual void Execute(CustomPassContext ctx) { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

