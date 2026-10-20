namespace UnityEngine.Rendering.HighDefinition;

public struct WaterSimSearchData
{
	[ReadOnly]
	public NativeArray<float4> displacementData; //Field offset: 0x0
	public float waterSurfaceElevation; //Field offset: 0x10
	public int simulationRes; //Field offset: 0x14
	public WaterSpectrumParameters spectrum; //Field offset: 0x18
	public WaterRenderingParameters rendering; //Field offset: 0x5C
	public int activeBandCount; //Field offset: 0xC0

}

