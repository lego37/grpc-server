namespace Uncapped.UI;

public class UIAudioComponent : MonoBehaviour, IInjectMenuDependencies
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private UIAudioEventConfig _audio; //Field offset: 0x28

	public UIAudioComponent() { }

	public void Play() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

