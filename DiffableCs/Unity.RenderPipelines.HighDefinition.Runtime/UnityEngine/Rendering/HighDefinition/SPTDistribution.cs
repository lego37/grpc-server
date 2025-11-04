namespace UnityEngine.Rendering.HighDefinition;

internal class SPTDistribution
{
	public static Double[2] s_PivotLUTData; //Field offset: 0x0
	private const int k_PivotLUTResolution = 64; //Field offset: 0x0
	private const int k_PivotLUTEntryDim = 4; //Field offset: 0x0
	private static SPTDistribution s_Instance; //Field offset: 0x8
	private int m_refCounting; //Field offset: 0x10
	private Texture2D m_PivotData; //Field offset: 0x18

	public static SPTDistribution instance
	{
		 get { } //Length: 301
	}

	private static SPTDistribution() { }

	private SPTDistribution() { }

	public void Bind(CommandBuffer cmd) { }

	public void Build() { }

	public void Cleanup() { }

	public static SPTDistribution get_instance() { }

	private void LoadLUT(Texture2D tex, Double[2] PivotData) { }

}

