namespace Uncapped;

public class AnnouncerManager : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		public Action<Announcer> onComplete; //Field offset: 0x10

		public <>c__DisplayClass37_0() { }

		internal void <LoadAsset>b__0(AsyncOperationHandle<Announcer> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public IntKey<AlertEventRequirementElement> ftueEvent; //Field offset: 0x10

		public <>c__DisplayClass50_0() { }

		internal bool <GetFTUEVOBasedOnEventIntKey>b__0(FTUEAnnouncerAudioPair pair) { }

	}

	private IAudioManager _audioManager; //Field offset: 0x20
	private Simulation _simulation; //Field offset: 0x28
	private IGameDependenciesProvider _dependencies; //Field offset: 0x30
	private SignalRouter _signalRouter; //Field offset: 0x38
	private Cosmetics _cosmetics; //Field offset: 0x40
	private ServiceManager _serviceManager; //Field offset: 0x48
	[CompilerGenerated]
	private AlertManager <AlertManager>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private MenuUIAudioManager <MenuUIAudioManager>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private InGameAnnouncer <SelectedGameAnnouncer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private MenuUIAnnouncer <SelectedMenuUIAnnouncer>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private IEnumerable<UI> <AnnouncerUIStreamIdNames>k__BackingField; //Field offset: 0x70
	public IntKey<CosmeticSlot> InGameAnnouncerCosmeticSlot; //Field offset: 0x78
	public IntKey<CosmeticSlot> MenuAnnouncerCosmeticSlot; //Field offset: 0x7C
	private Dictionary<IntKey`1<AlertEventRequirementElement>, List`1<AlertEvent>> _registeredAlertEvent; //Field offset: 0x80
	private SignalStream _previousScreenSignalStream; //Field offset: 0x88

	public private AlertManager AlertManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private IEnumerable<UI> AnnouncerUIStreamIdNames
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MenuUIAudioManager MenuUIAudioManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private InGameAnnouncer SelectedGameAnnouncer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MenuUIAnnouncer SelectedMenuUIAnnouncer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public AnnouncerManager() { }

	[CompilerGenerated]
	private void <UpdateEquipedAnnouncer>b__36_0(Announcer a) { }

	[CompilerGenerated]
	private void <UpdateEquipedAnnouncer>b__36_1(Announcer a) { }

	private void BucketAlertEvents() { }

	public override void Create() { }

	[CompilerGenerated]
	public AlertManager get_AlertManager() { }

	[CompilerGenerated]
	public IEnumerable<UI> get_AnnouncerUIStreamIdNames() { }

	[CompilerGenerated]
	public MenuUIAudioManager get_MenuUIAudioManager() { }

	[CompilerGenerated]
	public InGameAnnouncer get_SelectedGameAnnouncer() { }

	[CompilerGenerated]
	public MenuUIAnnouncer get_SelectedMenuUIAnnouncer() { }

	private CosmeticAnnouncerAssetReference GetEquipedAnnouncer(IntKey<CosmeticSlot> announcerSlot) { }

	public AudioContainer GetFTUEVOBasedOnEventIntKey(IntKey<AlertEventRequirementElement> ftueEvent) { }

	private void Init() { }

	public override void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void LoadAsset(AssetReference assetRef, Action<Announcer> onComplete = null, AssetMemoryBucket bucket = 5) { }

	public void LoadFTUEAnnoucer() { }

	private void OnCosmeticsChanged(CosmeticChangedEvent eventState) { }

	public void PlayFTUEAnnouncerAudio(IntKey<AlertEventRequirementElement> ftueVOEvent, AudioOwner audioOwner) { }

	public void PlayMenuAudioBasedOnSignal(Signal signal) { }

	public override void Release() { }

	[CompilerGenerated]
	private void set_AlertManager(AlertManager value) { }

	[CompilerGenerated]
	private void set_AnnouncerUIStreamIdNames(IEnumerable<UI> value) { }

	[CompilerGenerated]
	private void set_MenuUIAudioManager(MenuUIAudioManager value) { }

	[CompilerGenerated]
	private void set_SelectedGameAnnouncer(InGameAnnouncer value) { }

	[CompilerGenerated]
	private void set_SelectedMenuUIAnnouncer(MenuUIAnnouncer value) { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs arg) { }

	public void TriggerAlertEvent(EventContext eventContext, AlertEvent alertEvent) { }

	public void TriggerAnnouncerTimelineEvent(EventContext context, Unit eventOwner, Nullable<Vector3> eventPosition, IntKey<AlertEventRequirementElement> eventRequirement) { }

	public void TriggerUISoundEvent(IntKey<AlertEventRequirementElement> eventRequirement, int currentGameFrame = 0) { }

	private void UnloadAsset(AssetReference assetRef, AssetMemoryBucket bucket = 5) { }

	public void UnloadFTUEAnnouncer() { }

	private void UpdateEquipedAnnouncer() { }

}

