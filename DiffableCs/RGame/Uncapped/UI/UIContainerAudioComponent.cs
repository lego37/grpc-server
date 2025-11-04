namespace Uncapped.UI;

[RequireComponent(typeof(UIContainer))]
public class UIContainerAudioComponent : MonoBehaviour, ICreateHandler, IInjectMenuDependencies
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private IntKey<UIContainerAudioType> _type; //Field offset: 0x28
	[SerializeField]
	private AudioChannelType _channel; //Field offset: 0x2C
	[SerializeField]
	private SoundEventType _event; //Field offset: 0x30
	private UIContainer _uiContainer; //Field offset: 0x38

	public UIContainerAudioComponent() { }

	private void OnVisibilityChanged(VisibilityState state) { }

	private void Play(AudioContainer audioContainer) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

