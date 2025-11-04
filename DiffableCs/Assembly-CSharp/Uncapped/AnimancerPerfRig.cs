namespace Uncapped;

public class AnimancerPerfRig : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer; //Field offset: 0x20
	[SerializeField]
	private AnimationClip Idle; //Field offset: 0x28
	[SerializeField]
	private AnimationClip Walk; //Field offset: 0x30
	[SerializeField]
	private AnimationClip Fire; //Field offset: 0x38
	private AnimancerState _state; //Field offset: 0x40

	public AnimancerPerfRig() { }

	private void OnEnable() { }

	private void PlayFire() { }

	private void PlayIdle() { }

	private void PlayWalk() { }

}

