namespace UnityEngine.Rendering.HighDefinition;

internal struct LocalVolumetricFogList
{
	public List<OrientedBBox> bounds; //Field offset: 0x0
	public List<LocalVolumetricFogEngineData> density; //Field offset: 0x8
	public int volumeCount; //Field offset: 0x10

}

