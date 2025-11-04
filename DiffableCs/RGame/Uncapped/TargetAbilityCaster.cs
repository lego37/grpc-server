namespace Uncapped;

public abstract class TargetAbilityCaster : AbilityCaster
{
	[CompilerGenerated]
	private readonly Camera <Camera>k__BackingField; //Field offset: 0x38
	protected UnitManager _unitManager; //Field offset: 0x40
	private RaycastHit[] _rayHitCache; //Field offset: 0x48

	public Camera Camera
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected TargetAbilityCaster(AbilityGroup abilityGroup, UnitManager unitManager, CursorManager cursorProvider) { }

	[CompilerGenerated]
	public Camera get_Camera() { }

	protected bool HitTestGround(Vector2 position, out Vector3 hitPosition) { }

	protected bool HitTestLayer(Vector2 position, out Vector3 hitPosition, int layerMask) { }

}

