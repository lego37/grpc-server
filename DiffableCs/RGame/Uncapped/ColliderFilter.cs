namespace Uncapped;

public class ColliderFilter
{
	[Flags]
	internal enum Flags
	{
		None = 0,
		Click = 1,
		Drag = 2,
		MeleeVfx = 4,
		RangedVfx = 8,
		ImpactVfx = 16,
	}

	public const Flags AllFlags = 15; //Field offset: 0x0
	[SerializeField]
	private Collider _collider; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Which types should this collider be used for: click and drag interactions? melee and ranged vfx?")]
	private Flags _flags; //Field offset: 0x18

	public Collider Collider
	{
		 get { } //Length: 5
	}

	public Flags ColliderFlags
	{
		 get { } //Length: 4
	}

	public ColliderFilter(Collider collider) { }

	public Collider get_Collider() { }

	public Flags get_ColliderFlags() { }

}

