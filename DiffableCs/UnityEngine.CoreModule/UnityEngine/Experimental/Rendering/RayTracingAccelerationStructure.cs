namespace UnityEngine.Experimental.Rendering;

public sealed class RayTracingAccelerationStructure : IDisposable
{
	internal enum ManagementMode
	{
		Manual = 0,
		Automatic = 1,
	}

	internal struct RASSettings
	{
		public ManagementMode managementMode; //Field offset: 0x0
		public RayTracingModeMask rayTracingModeMask; //Field offset: 0x4
		public int layerMask; //Field offset: 0x8

	}

	[Flags]
	internal enum RayTracingModeMask
	{
		Nothing = 0,
		Static = 2,
		DynamicTransform = 4,
		DynamicGeometry = 8,
		Everything = 14,
	}

	internal IntPtr m_Ptr; //Field offset: 0x10

	public RayTracingAccelerationStructure() { }

	public void AddInstance(Renderer targetRenderer, RayTracingSubMeshFlags[] subMeshFlags, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255, uint id = 4294967295) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::AddInstanceSubMeshFlagsArray", HasExplicitThis = True)]
	private void AddInstanceSubMeshFlagsArray(Renderer targetRenderer, RayTracingSubMeshFlags[] subMeshFlags, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255, uint id = 4294967295) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::Build", HasExplicitThis = True)]
	public void Build(Vector3 relativeOrigin) { }

	public void Build() { }

	private void Build_Injected(ref Vector3 relativeOrigin) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::ClearInstances", HasExplicitThis = True)]
	public void ClearInstances() { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Create")]
	private static IntPtr Create(RASSettings desc) { }

	private static IntPtr Create_Injected(ref RASSettings desc) { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::CullInstances", HasExplicitThis = True)]
	public RayTracingInstanceCullingResults CullInstances(ref RayTracingInstanceCullingConfig cullingConfig) { }

	private void CullInstances_Injected(ref RayTracingInstanceCullingConfig cullingConfig, out RayTracingInstanceCullingResults ret) { }

	[FreeFunction("RayTracingAccelerationStructure_Bindings::Destroy")]
	private static void Destroy(RayTracingAccelerationStructure accelStruct) { }

	private void Dispose(bool disposing) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::GetInstanceCount", HasExplicitThis = True)]
	public uint GetInstanceCount() { }

	[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::GetSize", HasExplicitThis = True)]
	public ulong GetSize() { }

}

