namespace Uncapped;

public class PlayAnimancerOnEnable : MonoBehaviour
{
	private AnimancerComponent _animancer; //Field offset: 0x20
	private AnimancerState _currentState; //Field offset: 0x28
	[SerializeField]
	private AnimationClip _animation; //Field offset: 0x30

	public PlayAnimancerOnEnable() { }

	protected void Awake() { }

	protected void OnEnable() { }

	public void SetOnEndCallback(Action cb) { }

}

