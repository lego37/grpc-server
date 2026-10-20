namespace UnityEngine.Rendering.HighDefinition;

internal class PreIntegratedFGD
{
	internal enum FGDIndex
	{
		FGD_GGXAndDisneyDiffuse = 0,
		FGD_CharlieAndFabricLambert = 1,
		FGD_Marschner = 2,
		Count = 3,
	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\Material\\PreIntegratedFGD\\PreIntegratedFGD.cs")]
	internal enum FGDTexture
	{
		Resolution = 64,
	}

	private static PreIntegratedFGD s_Instance; //Field offset: 0x0
	private Boolean[] m_isInit; //Field offset: 0x10
	private Int32[] m_refCounting; //Field offset: 0x18
	private Material[] m_PreIntegratedFGDMaterial; //Field offset: 0x20
	private RenderTexture[] m_PreIntegratedFGD; //Field offset: 0x28

	public static PreIntegratedFGD instance
	{
		 get { } //Length: 215
	}

	private PreIntegratedFGD() { }

	public void Bind(CommandBuffer cmd, FGDIndex index) { }

	public void Build(FGDIndex index) { }

	public void Cleanup(FGDIndex index) { }

	public static PreIntegratedFGD get_instance() { }

	public void RenderInit(FGDIndex index, CommandBuffer cmd) { }

}

