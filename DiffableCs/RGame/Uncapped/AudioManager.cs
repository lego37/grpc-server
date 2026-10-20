namespace Uncapped;

[ExecuteAlways]
public class AudioManager : MonoBehaviour, IAudioManager
{
	[CompilerGenerated]
	private struct <>c__DisplayClass71_0
	{
		public AudioMixer audioMixer; //Field offset: 0x0

	}

	private static bool HasDefaultValue; //Field offset: 0x0
	[CompilerGenerated]
	private static float <DefaultMasterVolume>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private static float <DefaultMusicVolume>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static float <DefaultSFXVolume>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private static float <DefaultEnvironmentVolume>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static float <DefaultDialogVolume>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private static float <DefaultAnnouncerVolume>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static float <DefaultUnitVolume>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private static float <DefaultUnitMovementVolume>k__BackingField; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Set of sounds used for UI audio events.")]
	private UIAudioTemplate _uiAudioTemplate; //Field offset: 0x20
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x28
	private Dictionary<AudioContainer, AudioContainerState> _audioContainerStates; //Field offset: 0x30
	private Dictionary<SoundCollection, SoundCollectionState> _soundState; //Field offset: 0x38
	private IdRegistry _playerbackContextRegistry; //Field offset: 0x40
	private Dictionary<Int32, AudioOwner> _registeredAudioOwner; //Field offset: 0x48
	private Dictionary<PlaybackContextHandle, PlaybackContext> _activePlayback; //Field offset: 0x50
	private List<LoopUpdateContext> _updatingContext; //Field offset: 0x58
	private PriorityQueue<PlaybackContextHandle, Double> _futureSoundEventList; //Field offset: 0x60
	private Queue<QueuedMixerEvent> _mixerEventQueue; //Field offset: 0x68
	private SortedList<Double, List`1<QueuedMixerEvent>> _futureMixerEventList; //Field offset: 0x70
	private SparseDataSet<UInt32> _soundTypeEventCount; //Field offset: 0x78
	private Dictionary<UInt32, UInt32> _soundTypeCountSum; //Field offset: 0x80
	[FormerlySerializedAs("_masterMixer")]
	public AudioMixer MasterMixer; //Field offset: 0x88
	private Dictionary<AudioChannelType, AudioChannelState> _audioChannels; //Field offset: 0x90
	private UnitSelector _unitSelector; //Field offset: 0x98
	private UnitManager _unitManager; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8
	private Simulation _simulation; //Field offset: 0xB0
	private GameServerIntegration _gameServerIntegration; //Field offset: 0xB8
	private AudioSourceManager _audioSourceManager; //Field offset: 0xC0
	private CoroutineHandle _processUpdateHandle; //Field offset: 0xC8
	private AudioListenerControllable _mainListener; //Field offset: 0xD0
	private List<AudioContainer> _cyclicDetectionVisitedNodes; //Field offset: 0xD8

	public private static float DefaultAnnouncerVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultDialogVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultEnvironmentVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultMasterVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultMusicVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultSFXVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultUnitMovementVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public private static float DefaultUnitVolume
	{
		[CompilerGenerated]
		 get { } //Length: 61
		[CompilerGenerated]
		private set { } //Length: 74
	}

	public UIAudioTemplate UIAudioTemplate
	{
		 get { } //Length: 5
	}

	public AudioManager() { }

	[CompilerGenerated]
	internal static float <InitializeAudioMixer>g__GetMixerFloat|71_0(string parameter, ref <>c__DisplayClass71_0 unnamed_param_1) { }

	public bool ApplyLimitLoop(PlaybackContextHandle lookup) { }

	private void AudioSourceMan_AudioFinished(IReadOnlySparseSet finishedAudio) { }

	public override void CancelPlayback(PlaybackContextHandle lookup, bool stopNow) { }

	private bool CanPlaySoundEvent(Nullable<Int32> audioOwner, AudioContainerState audioContainerState, AudioChannelType audioChannelType, SoundEventType soundEventType) { }

	public void DeRegisterOwner(AudioOwner owner) { }

	[CompilerGenerated]
	public static float get_DefaultAnnouncerVolume() { }

	[CompilerGenerated]
	public static float get_DefaultDialogVolume() { }

	[CompilerGenerated]
	public static float get_DefaultEnvironmentVolume() { }

	[CompilerGenerated]
	public static float get_DefaultMasterVolume() { }

	[CompilerGenerated]
	public static float get_DefaultMusicVolume() { }

	[CompilerGenerated]
	public static float get_DefaultSFXVolume() { }

	[CompilerGenerated]
	public static float get_DefaultUnitMovementVolume() { }

	[CompilerGenerated]
	public static float get_DefaultUnitVolume() { }

	public UIAudioTemplate get_UIAudioTemplate() { }

	public AudioChannelState GetAudioChannel(AudioChannelType type) { }

	public float GetMusicMasterPitch() { }

	public override AudioOwner GetOwner(int ownerId) { }

	public void HandleFocus(bool focus) { }

	[RuntimeInitializeOnLoadMethod]
	private static void Init() { }

	public void Init(AudioSourceManager audioSourceManager, IGameDependenciesProvider deps, Simulation simulation) { }

	public void InitializeAudioConfiguration() { }

	internal static void InitializeAudioMixer(AudioMixer audioMixer) { }

	public void InitializeAudioMixer() { }

	private void InternalUpdate() { }

	protected void LateUpdate() { }

	private void OnControlGroupChanged(ControlGroupChangedSignal controlGroupChangedSignal) { }

	private void OnHideLoadingScreen(HideLoadingScreenSignal _) { }

	private void OnLooseAudio(LooseAudioSignal signal) { }

	private void OnPlayerJoined(SimPlayer player) { }

	private void OnShowLoadingScreen(ShowLoadingScreenSignal _) { }

	public bool OverFlowDetection(PlaybackContext context, string tryPlayClipName) { }

	public override PlaybackContextHandle PlayAudio(AudioOwner audioOwner, AudioContainerState soundCollectionState, double scheduledDspTime = 0, AudioChannelType audioChannelType = 0, SoundEventType soundEventType = 0, LostOwnerReleaseBehaviour lostOwnerBehaviour = 1, Nullable<Vector3> soundPosition = null, IntKey<TransformLabel> attachTo = null) { }

	public override void PlayAudioConfirmation(AbilityGroupType abilityType, Vector3 targetLocation) { }

	public static void PlayMixerEvent(QueuedMixerEvent mixerEvent) { }

	private void PlayRallyPointPlacedSound(Vector3 rallyPoint) { }

	private PlaybackContextHandle PlaySoundEvent(PlaybackContext playbackContext, bool isScheduledLoop = false) { }

	private void PlayUnitDialogAttackSound(Vector3 attackingAt) { }

	private void PlayUnitDialogMoveSound(Vector3 movingTo) { }

	public override AudioContainerState RegisterAudioContainer(AudioContainer definition) { }

	public override void RegisterOwner(AudioOwner owner) { }

	public SoundCollectionState RegisterSoundCollectionState(SoundCollection definition) { }

	public void RegisterUpdate(PlaybackContextHandle context) { }

	private void ReleasePlayBackContext(PlaybackContext release) { }

	private void RemoveSoundEvent(SoundEventType soundEventType) { }

	public void RescheduleMixerEvent(double oldTime, float newTime) { }

	public void ResetAudio() { }

	public void ResetAudioStates() { }

	public override PlaybackContext Resolve(PlaybackContextHandle lookup) { }

	public void ScheduleMixerEvent(QueuedMixerEvent mixerEvent, double futureTime) { }

	public void ScheduleSoundEvent(PlaybackContextHandle handle, double futureTime) { }

	[CompilerGenerated]
	private static void set_DefaultAnnouncerVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultDialogVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultEnvironmentVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultMasterVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultMusicVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultSFXVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultUnitMovementVolume(float value) { }

	[CompilerGenerated]
	private static void set_DefaultUnitVolume(float value) { }

	private static void SetVolume(AudioMixer mixer, string parameter, Variable volumeVariable, float defaultVolume, float sentinelValue) { }

	private bool ShouldCleanUp(PlaybackContext context) { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs _) { }

	public bool TryGetPlaybackContext(SoundEventType soundEventType, out PlaybackContext context) { }

	private override void Uncapped.IAudioManager.UpdateAudioMixerValue(string exposedParameter, float value) { }

}

