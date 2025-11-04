namespace Uncapped.Signals;

public struct RootedVFXSignal
{
	public VisualEffect VFX; //Field offset: 0x0
	public Transform Root; //Field offset: 0x8
	public uint SimID; //Field offset: 0x10
	public Id EventOwnerId; //Field offset: 0x14
	public EntityConfig OwnerConfig; //Field offset: 0x18
	public float Delay; //Field offset: 0x20
	public bool AllowPostDead; //Field offset: 0x24
	public Nullable<Vector3> Direction; //Field offset: 0x28
	public Nullable<Single> Speed; //Field offset: 0x38
	public Nullable<Single> Lifetime; //Field offset: 0x40
	public Unit Target; //Field offset: 0x48
	public Vector3 Endpoint; //Field offset: 0x50

}

