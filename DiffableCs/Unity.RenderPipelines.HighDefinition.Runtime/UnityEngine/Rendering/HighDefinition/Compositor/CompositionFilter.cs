namespace UnityEngine.Rendering.HighDefinition.Compositor;

internal class CompositionFilter
{
	internal enum FilterType
	{
		CHROMA_KEYING = 0,
		ALPHA_MASK = 1,
	}

	public FilterType filterType; //Field offset: 0x10
	public Color maskColor; //Field offset: 0x14
	public float keyThreshold; //Field offset: 0x24
	public float keyTolerance; //Field offset: 0x28
	[Range(0, 1)]
	public float spillRemoval; //Field offset: 0x2C
	public Texture alphaMask; //Field offset: 0x30

	public CompositionFilter() { }

	public static CompositionFilter Create(FilterType type) { }

}

