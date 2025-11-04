namespace UnityEngine.Rendering.HighDefinition;

public abstract class CustomPostProcessVolumeComponent : VolumeComponent
{
	internal static HashSet<CustomPostProcessVolumeComponent> instances; //Field offset: 0x0
	private bool m_IsInitialized; //Field offset: 0x38
	internal string typeName; //Field offset: 0x40

	public override CustomPostProcessInjectionPoint injectionPoint
	{
		 get { } //Length: 6
	}

	public override bool visibleInSceneView
	{
		 get { } //Length: 3
	}

	private static CustomPostProcessVolumeComponent() { }

	protected CustomPostProcessVolumeComponent() { }

	public override void Cleanup() { }

	internal static void CleanupAllCustomPostProcesses() { }

	internal void CleanupInternal() { }

	public override CustomPostProcessInjectionPoint get_injectionPoint() { }

	public override bool get_visibleInSceneView() { }

	protected virtual void OnDisable() { }

	public abstract void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination) { }

	public override void Setup() { }

	internal void SetupIfNeeded() { }

}

