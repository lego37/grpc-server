namespace Uncapped.FogOfWar;

public class Blur
{
	private RenderTexture _target; //Field offset: 0x10
	private RenderTexture _source; //Field offset: 0x18
	private Material _blurMaterial; //Field offset: 0x20

	public Blur(Material blurMaterial) { }

	public Texture Apply(RenderTexture fogtexture, int resolution, int amount, int iterations, BlurType type) { }

	private void SetKeywordEnabled(Material material, string keyword, bool enable) { }

	private void SetupRenderTarget(int resolution, ref RenderTexture tex) { }

}

