namespace Uncapped;

public class HardpointData
{
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> Launch; //Field offset: 0x10
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> Payload; //Field offset: 0x14

	public HardpointData() { }

}

