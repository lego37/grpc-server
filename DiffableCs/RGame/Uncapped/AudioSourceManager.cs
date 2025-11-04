namespace Uncapped;

public class AudioSourceManager : ITimePresenter
{
	private const int MaxAudioObjectCount = 512; //Field offset: 0x0
	public Action<IReadOnlySparseSet> AudioFinished; //Field offset: 0x10
	private AudioSourcePool _audioSourcePool; //Field offset: 0x18
	private SparseDataSet<ActiveAudioSource> _inUseAudioSources; //Field offset: 0x20
	private SparseSet _tempFinishedAudio; //Field offset: 0x28
	private IdRegistry _activeAudioSourceIdRegistry; //Field offset: 0x30
	private float _musicPitch; //Field offset: 0x38
	private float _sfxPitch; //Field offset: 0x3C
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x40
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x48

	public AudioSourceManager() { }

	public void EditorReset(bool editorShutDown) { }

	private bool FadeOutAudioSource(ActiveAudioSource fadeOutSource) { }

	private void FadeToAudioSource(ActiveAudioSource fadeInSource) { }

	public ActiveAudioSource GetAvailableAudioSource(IntKey<TransformLabel> attachTo, bool canUseReserve) { }

	public ReadOnlySpan<ActiveAudioSource> GetInUseSources() { }

	public void Init(ClientGlobalConfigDefinition clientGlobalConfig, GameServerIntegration gameServerIntegration) { }

	private void InternalUpdate() { }

	public void ProcessUpdate() { }

	public void Reset() { }

	public ActiveAudioSource Resolve(uint handle) { }

	private override void Uncapped.ITimePresenter.SetTimeScale(float timeScale) { }

}

