namespace Uncapped.UI;

[RequireComponent(typeof(UIAnimator))]
public class UIAnimatorAudioComponent : MonoBehaviour, ICreateHandler, IInjectMenuDependencies
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private IntKey<UIAnimatorAudioType> _type; //Field offset: 0x28
	[SerializeField]
	private AudioChannelType _channel; //Field offset: 0x2C
	[SerializeField]
	private SoundEventType _event; //Field offset: 0x30
	private UIAnimator _uiAnimator; //Field offset: 0x38

	public UIAnimatorAudioComponent() { }

	private void OnLoopInvoked() { }

	private void OnPlay(bool inReverse) { }

	private void Play(AudioContainer audioContainer) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

