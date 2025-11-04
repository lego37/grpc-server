namespace Uncapped;

public struct InstancedVFXPayload
{
	[SerializeField]
	public VisualEffect VFX; //Field offset: 0x0
	[FilterByLocalPrefab]
	public IntKey<TransformLabel> RootLabel; //Field offset: 0x8
	[FilterByLocalPrefab]
	public float Delay; //Field offset: 0xC
	[FilterByLocalPrefab]
	public bool PlayAfterDead; //Field offset: 0x10

}

