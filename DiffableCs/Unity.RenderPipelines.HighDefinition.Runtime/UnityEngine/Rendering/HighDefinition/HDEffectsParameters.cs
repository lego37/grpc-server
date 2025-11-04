namespace UnityEngine.Rendering.HighDefinition;

public struct HDEffectsParameters
{
	public bool shadows; //Field offset: 0x0
	public bool ambientOcclusion; //Field offset: 0x1
	public int aoLayerMask; //Field offset: 0x4
	public bool reflections; //Field offset: 0x8
	public int reflLayerMask; //Field offset: 0xC
	public bool globalIllumination; //Field offset: 0x10
	public int giLayerMask; //Field offset: 0x14
	public bool recursiveRendering; //Field offset: 0x18
	public int recursiveLayerMask; //Field offset: 0x1C
	public bool subSurface; //Field offset: 0x20
	public bool pathTracing; //Field offset: 0x21
	public int ptLayerMask; //Field offset: 0x24
	public bool rayTracingRequired; //Field offset: 0x28

}

