namespace UnityEngine.Rendering.HighDefinition;

internal class HDRTASManager
{
	public RayTracingAccelerationStructure rtas; //Field offset: 0x10
	public RayTracingInstanceCullingConfig cullingConfig; //Field offset: 0x18
	public List<RayTracingInstanceCullingTest> instanceTestArray; //Field offset: 0xC0
	internal Plane[] rtCullingPlaneArray; //Field offset: 0xC8
	private RayTracingInstanceCullingTest ShT_CT; //Field offset: 0xD0
	private RayTracingInstanceCullingTest ShO_CT; //Field offset: 0xE0
	private RayTracingInstanceCullingTest AO_CT; //Field offset: 0xF0
	private RayTracingInstanceCullingTest Refl_CT; //Field offset: 0x100
	private RayTracingInstanceCullingTest GI_CT; //Field offset: 0x110
	private RayTracingInstanceCullingTest RR_CT; //Field offset: 0x120
	private RayTracingInstanceCullingTest SSS_CT; //Field offset: 0x130
	private RayTracingInstanceCullingTest PT_CT; //Field offset: 0x140
	public bool transformsDirty; //Field offset: 0x150
	public bool materialsDirty; //Field offset: 0x151

	public HDRTASManager() { }

	public void Build(HDCamera hdCamera) { }

	public RayTracingInstanceCullingResults Cull(HDCamera hdCamera, in HDEffectsParameters parameters) { }

	public void Initialize() { }

	public void ReleaseResources() { }

	public void Reset() { }

	private void SetupCullingData(HDCamera hdCamera, bool pathTracingEnabled) { }

}

