namespace Uncapped;

public class AnimancerTestRig : MonoBehaviour
{
	private enum UnitState
	{
		IDLE = 0,
		WALKING = 1,
		DEPLOYED = 2,
		FIRING = 3,
		TRANSITIONING = 4,
	}

	[SerializeField]
	private AnimancerComponent Animancer; //Field offset: 0x20
	[SerializeField]
	private ClipTransition Idle; //Field offset: 0x28
	[SerializeField]
	private ClipTransition Walk; //Field offset: 0x30
	[SerializeField]
	private ClipTransition WalkToIdle; //Field offset: 0x38
	[SerializeField]
	private ClipTransition IdleToWalk; //Field offset: 0x40
	public VisualEffect MovementFX; //Field offset: 0x48
	private UnitState myState; //Field offset: 0x50

	public AnimancerTestRig() { }

	private void OnEnable() { }

	public void OnMovementFXUpdate(float val) { }

	private void OnWalkEndTransitionEnd() { }

	private void OnWalkStartTransitionEnd() { }

	public void TriggerEvent() { }

}

