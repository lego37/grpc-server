namespace Uncapped;

public class AudioOnSpawn : MonoBehaviour, IInjectGameDependencies, IInitializeHandler
{
	public AudioContainer Audio; //Field offset: 0x20
	private IAudioManager _audioManager; //Field offset: 0x28

	public AudioOnSpawn() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

