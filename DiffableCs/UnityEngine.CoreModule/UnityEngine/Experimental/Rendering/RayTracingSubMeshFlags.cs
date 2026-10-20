namespace UnityEngine.Experimental.Rendering;

[Flags]
[NativeHeader("Runtime/Shaders/RayTracingAccelerationStructure.h")]
[NativeHeader("Runtime/Export/Graphics/RayTracingAccelerationStructure.bindings.h")]
[UsedByNativeCode]
public enum RayTracingSubMeshFlags
{
	Disabled = 0,
	Enabled = 1,
	ClosestHitOnly = 2,
	UniqueAnyHitCalls = 4,
}

