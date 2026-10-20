namespace UnityEngine.Rendering.HighDefinition.Compositor;

internal class CompositorCameraRegistry
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Camera> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CleanUpCameraOrphans>b__5_0(Camera x) { }

	}

	private static List<Camera> s_CompositorManagedCameras; //Field offset: 0x0
	private static CompositorCameraRegistry s_CompositorCameraRegistry; //Field offset: 0x8

	private static CompositorCameraRegistry() { }

	public CompositorCameraRegistry() { }

	internal void CleanUpCameraOrphans(List<CompositorLayer> layers = null) { }

	public static CompositorCameraRegistry GetInstance() { }

	internal void PrinCameraIDs() { }

	internal void RegisterInternalCamera(Camera camera) { }

	internal void UnregisterInternalCamera(Camera camera) { }

}

