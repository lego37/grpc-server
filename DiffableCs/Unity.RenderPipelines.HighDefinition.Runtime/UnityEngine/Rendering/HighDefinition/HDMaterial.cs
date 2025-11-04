namespace UnityEngine.Rendering.HighDefinition;

public static class HDMaterial
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string subTarget; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <GetShaderID>b__0(string m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public string shaderName; //Field offset: 0x10

		public <>c__DisplayClass5_1() { }

		internal bool <GetShaderID>b__1(string m) { }

	}

	public sealed class MaterialResetter : MulticastDelegate
	{

		public MaterialResetter(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Material material, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(Material material) { }

	}

	internal enum RenderingPass
	{
		BeforeRefraction = 0,
		Default = 1,
		AfterPostProcess = 2,
		LowResolution = 3,
	}

	public enum ShaderID
	{
		Lit = 0,
		LitTesselation = 1,
		LayeredLit = 2,
		LayeredLitTesselation = 3,
		Unlit = 4,
		Decal = 5,
		TerrainLit = 6,
		AxF = 7,
		Count_Standard = 8,
		SG_Unlit = 8,
		SG_Lit = 9,
		SG_Hair = 10,
		SG_Fabric = 11,
		SG_StackLit = 12,
		SG_Decal = 13,
		SG_Eye = 14,
		SG_Water = 15,
		SG_FogVolume = 16,
		Count_All = 17,
		Count_ShaderGraph = 9,
		SG_External = -1,
	}

	internal static readonly String[] s_ShaderPaths; //Field offset: 0x0
	internal static readonly String[] s_SubTargetIds; //Field offset: 0x8
	internal static Dictionary<ShaderID, MaterialResetter> k_PlainShadersMaterialResetters; //Field offset: 0x10

	private static HDMaterial() { }

	internal static ShaderID GetShaderID(Material material) { }

	public static bool GetUseEmissiveIntensity(Material material) { }

	internal static bool IsShaderGraph(Material material) { }

	internal static void RemoveMaterialKeyword(Material material, ShaderID shaderID) { }

	private static RenderQueueType RenderingPassToQueue(RenderingPass pass, bool isTransparent) { }

	public static void SetAlphaClipping(Material material, bool value) { }

	public static void SetAlphaCutoff(Material material, float cutoff) { }

	public static void SetDiffusionProfile(Material material, DiffusionProfileSettings profile) { }

	public static void SetDiffusionProfileShaderGraph(Material material, DiffusionProfileSettings profile, string referenceName) { }

	public static void SetEmissiveColor(Material material, Color value) { }

	public static void SetEmissiveIntensity(Material material, float intensity, EmissiveIntensityUnit unit) { }

	public static void SetRenderingPass(Material material, RenderingPass value) { }

	public static void SetSurfaceType(Material material, bool transparent) { }

	public static void SetUseEmissiveIntensity(Material material, bool value) { }

	public static bool ValidateMaterial(Material material) { }

}

