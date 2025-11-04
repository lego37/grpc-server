namespace UnityEngine.Experimental.Rendering;

public struct RayTracingInstanceMaterialConfig
{
	public int renderQueueLowerBound; //Field offset: 0x0
	public int renderQueueUpperBound; //Field offset: 0x4
	public RayTracingInstanceCullingShaderTagConfig[] optionalShaderTags; //Field offset: 0x8
	public String[] optionalShaderKeywords; //Field offset: 0x10

}

