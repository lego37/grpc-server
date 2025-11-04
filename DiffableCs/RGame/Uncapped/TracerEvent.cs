namespace Uncapped;

public struct TracerEvent
{
	public uint AttackerId; //Field offset: 0x0
	public EntityConfig AttackerConfig; //Field offset: 0x8
	public float MaxDistance; //Field offset: 0x10
	public int VolleyCount; //Field offset: 0x14
	public Nullable<Single> HalfFOV; //Field offset: 0x18
	public List<Transform> AttachTo; //Field offset: 0x20
	public VisualEffect MuzzleEffect; //Field offset: 0x28
	public VisualEffect TracerEffect; //Field offset: 0x30
	public VisualEffect ImpactEffect; //Field offset: 0x38
	public TracerData Data; //Field offset: 0x40

}

