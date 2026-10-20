namespace UnityEngine.Rendering.HighDefinition;

internal class HDRuntimeReflectionSystem : ScriptableRuntimeReflectionSystem
{
	private static HDRuntimeReflectionSystem k_instance; //Field offset: 0x0

	private static HDRuntimeReflectionSystem() { }

	public HDRuntimeReflectionSystem() { }

	[RuntimeInitializeOnLoadMethod]
	private static void Initialize() { }

	public virtual bool TickRealtimeProbes() { }

}

