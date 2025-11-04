namespace Uncapped;

public class PlayAnimancerClipsAutoHide : MonoBehaviour
{
	private struct AnimancerComponentClip
	{
		public AnimancerComponent AnimancerComponent; //Field offset: 0x0
		public AnimationClip Clip; //Field offset: 0x8

	}

	[Header("Clip to play that will auto-hide hierarchy when finished")]
	[SerializeField]
	private AnimancerComponentClip _autoHideClip; //Field offset: 0x20
	[Header("Other clips to play - if longer than AutoHideClip in length, then will get cut-off")]
	[SerializeField]
	private AnimancerComponentClip[] _clips; //Field offset: 0x30
	private AnimancerState _currentState; //Field offset: 0x38

	public PlayAnimancerClipsAutoHide() { }

	public void Hide() { }

	public void Play() { }

}

