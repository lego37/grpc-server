namespace UnityEngine.Rendering.HighDefinition;

public sealed class BlueNoise
{
	public struct DitheredTextureSet
	{
		public Texture2D owenScrambled256Tex; //Field offset: 0x0
		public Texture2D scramblingTile; //Field offset: 0x8
		public Texture2D rankingTile; //Field offset: 0x10
		public Texture2D scramblingTex; //Field offset: 0x18

	}

	private static readonly Random m_Random; //Field offset: 0x0
	private readonly Texture2D[] m_Textures16L; //Field offset: 0x10
	private readonly Texture2D[] m_Textures16RGB; //Field offset: 0x18
	private Texture2DArray m_TextureArray16L; //Field offset: 0x20
	private Texture2DArray m_TextureArray16RGB; //Field offset: 0x28
	private HDRenderPipelineRuntimeResources m_RenderPipelineResources; //Field offset: 0x30

	public Texture2DArray textureArray16L
	{
		 get { } //Length: 5
	}

	public Texture2DArray textureArray16RGB
	{
		 get { } //Length: 5
	}

	public Texture2D[] textures16L
	{
		 get { } //Length: 5
	}

	public Texture2D[] textures16RGB
	{
		 get { } //Length: 5
	}

	private static BlueNoise() { }

	internal BlueNoise(HDRenderPipelineRuntimeResources resources) { }

	internal void BindDitheredRNGData1SPP(CommandBuffer cmd) { }

	internal void BindDitheredRNGData256SPP(CommandBuffer cmd) { }

	internal void BindDitheredRNGData8SPP(CommandBuffer cmd) { }

	internal static void BindDitheredTextureSet(CommandBuffer cmd, DitheredTextureSet ditheredTextureSet) { }

	public void Cleanup() { }

	internal DitheredTextureSet DitheredTextureSet1SPP() { }

	internal DitheredTextureSet DitheredTextureSet256SPP() { }

	internal DitheredTextureSet DitheredTextureSet8SPP() { }

	public Texture2DArray get_textureArray16L() { }

	public Texture2DArray get_textureArray16RGB() { }

	public Texture2D[] get_textures16L() { }

	public Texture2D[] get_textures16RGB() { }

	public Texture2D GetRandom16L() { }

	public Texture2D GetRandom16RGB() { }

	private static void InitTextures(int size, TextureFormat format, Texture2D[] sourceTextures, out Texture2D[] destination, out Texture2DArray destinationArray) { }

}

