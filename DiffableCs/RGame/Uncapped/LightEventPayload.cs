namespace Uncapped;

public struct LightEventPayload
{
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> LightLabel; //Field offset: 0x0
	[FilterByLocalPrefab]
	public float Duration; //Field offset: 0x4
	public bool Permanent; //Field offset: 0x8

}

