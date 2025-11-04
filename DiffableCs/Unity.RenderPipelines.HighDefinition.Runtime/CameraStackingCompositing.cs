//Type is in global namespace

public static class CameraStackingCompositing
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<HDCameraUI> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <RenderPreUIOverlay>b__9_0(HDCameraUI c0, HDCameraUI c1) { }

	}

	public static ProfilingSampler compositingSampler; //Field offset: 0x0
	public static List<HDCameraUI> uiList; //Field offset: 0x8
	public static Dictionary<Camera, HDAdditionalCameraData> hdAdditionalCameraData; //Field offset: 0x10
	public static Material compositingMaterial; //Field offset: 0x18
	private static MaterialPropertyBlock uiProperties; //Field offset: 0x20

	private static CameraStackingCompositing() { }

	private static void EndCameraRendering(ScriptableRenderContext ctx, Camera camera) { }

	[RuntimeInitializeOnLoadMethod]
	private static void OnLoad() { }

	private static void PreUIOverlay(RenderGraphContext ctx, Camera camera) { }

	private static void RenderPreUIOverlay(ScriptableRenderContext renderContext, CommandBuffer cmd, Camera camera) { }

}

