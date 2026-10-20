namespace Uncapped.UI;

public class UIOnEnableAudioComponent : MonoBehaviour, ICreateHandler, IInjectMenuDependencies
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private UIAudioEventConfig _audio; //Field offset: 0x28
	private bool _playOnCreate; //Field offset: 0x30

	public UIOnEnableAudioComponent() { }

	protected void OnEnable() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

