namespace UnityEngine.Experimental.Rendering;

public struct RayTracingInstanceCullingConfig
{
	public RayTracingInstanceCullingFlags flags; //Field offset: 0x0
	public Vector3 sphereCenter; //Field offset: 0x4
	public float sphereRadius; //Field offset: 0x10
	public Plane[] planes; //Field offset: 0x18
	public RayTracingInstanceCullingTest[] instanceTests; //Field offset: 0x20
	public RayTracingInstanceCullingMaterialTest materialTest; //Field offset: 0x28
	public RayTracingInstanceMaterialConfig transparentMaterialConfig; //Field offset: 0x38
	public RayTracingInstanceMaterialConfig alphaTestedMaterialConfig; //Field offset: 0x50
	public RayTracingSubMeshFlagsConfig subMeshFlagsConfig; //Field offset: 0x68
	public RayTracingInstanceTriangleCullingConfig triangleCullingConfig; //Field offset: 0x78
	public LODParameters lodParameters; //Field offset: 0x88

}

