namespace Uncapped.Systems;

public class SectorAudioData
{
	public int EntityCount; //Field offset: 0x10
	public float2 PositionSum; //Field offset: 0x14
	public Vector3 AvgPosition; //Field offset: 0x1C

	public SectorAudioData() { }

	public void Conclude() { }

}

