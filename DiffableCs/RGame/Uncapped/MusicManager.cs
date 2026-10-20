namespace Uncapped;

public class MusicManager : BaseListener
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IngameMusicTrackElement, Int32> <>9__50_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <HandleApplicationQuit>b__50_1(IngameMusicTrackElement element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public IngameMusicTrackElement element; //Field offset: 0x10

		public <>c__DisplayClass50_0() { }

		internal bool <HandleApplicationQuit>b__2(SoundClip x) { }

	}

	[SerializeField]
	private StreamId _loadoutScreenSignal; //Field offset: 0x38
	[SerializeField]
	private StreamId _mainScreenSignal; //Field offset: 0x40
	[SerializeField]
	private List<AudioContainer> _playlists; //Field offset: 0x48
	[SerializeField]
	private AudioContainer _inGamePlaylist; //Field offset: 0x50
	[SerializeField]
	private AudioContainer _lobbyPlaylist; //Field offset: 0x58
	[SerializeField]
	private LoopContainer _playerSelectedInGamePlaylist; //Field offset: 0x60
	[SerializeField]
	private AudioContainer _suddenDeathPlaylist; //Field offset: 0x68
	[SerializeField]
	private AudioContainer _ftuePlaylist; //Field offset: 0x70
	[SerializeField]
	private AudioContainer _editDeckPlaylist; //Field offset: 0x78
	[SerializeField]
	[Tooltip("How many seconds should we fade out the last-played track before balance of power Playlist starts?")]
	private float _balanceOfPowerFadeOut; //Field offset: 0x80
	private bool _suddenDeathTriggered; //Field offset: 0x84
	private bool _balanceOfPowerTriggered; //Field offset: 0x85
	private IngameMusicTrackTable _musicTrackTable; //Field offset: 0x88
	private AudioManager _audioManager; //Field offset: 0x90
	private AudioSourceManager _audioSourceManager; //Field offset: 0x98
	private Simulation _simulation; //Field offset: 0xA0
	private IDeckSelector _deckSelector; //Field offset: 0xA8
	private AudioOwner _audioOwner; //Field offset: 0xB0
	private AudioContainer _currentPlaylist; //Field offset: 0xB8
	private List<SignalStream> _uiScreenSignalStream; //Field offset: 0xC0
	private SignalStream _loadoutScreenSignalStream; //Field offset: 0xC8
	private SignalStream _mainScreenSignalStream; //Field offset: 0xD0

	public AudioOwner AudioOwner
	{
		 get { } //Length: 8
	}

	public float BalanceOfPowerFadeOut
	{
		 get { } //Length: 9
	}

	public AudioContainer BalanceOfPowerPlaylist
	{
		 get { } //Length: 5
	}

	public AudioContainer EditDeckPlaylist
	{
		 get { } //Length: 5
	}

	public AudioContainer FTUEPlaylist
	{
		 get { } //Length: 5
	}

	public AudioContainer InGamePlaylist
	{
		 get { } //Length: 5
	}

	public AudioContainer LobbyPlaylist
	{
		 get { } //Length: 5
	}

	public int PlayerSelectedTrackCount
	{
		 get { } //Length: 44
	}

	public List<AudioContainer> Playlists
	{
		 get { } //Length: 5
	}

	public AudioContainer SuddenDeathPlaylist
	{
		 get { } //Length: 5
	}

	public MusicManager() { }

	[CompilerGenerated]
	private bool <HandleApplicationQuit>b__50_0(IngameMusicTrackElement element) { }

	public void AddToPlayerSelectedInGamePlaylist(AudioContainer musicTrack) { }

	public void CleanUp() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public void FadeCurrentPlaylist(bool stopAbruptly, float fadeOut = 0,1) { }

	public AudioOwner get_AudioOwner() { }

	public float get_BalanceOfPowerFadeOut() { }

	public AudioContainer get_BalanceOfPowerPlaylist() { }

	public AudioContainer get_EditDeckPlaylist() { }

	public AudioContainer get_FTUEPlaylist() { }

	public AudioContainer get_InGamePlaylist() { }

	public AudioContainer get_LobbyPlaylist() { }

	public int get_PlayerSelectedTrackCount() { }

	public List<AudioContainer> get_Playlists() { }

	public AudioContainer get_SuddenDeathPlaylist() { }

	public void HandleApplicationQuit() { }

	public void Init(AudioManager audioManager, AudioSourceManager audioSourceManager, Simulation simulation, IDeckSelector deckSelector) { }

	public bool IsMusicTrackSelected(AudioContainer musicTrack) { }

	private void LoadPlayerSelectedMusicPlaylist() { }

	public void LoadPlaylist(int index) { }

	public void PauseCurrentPlaylist() { }

	protected virtual void ProcessSignal(Signal signal) { }

	private void QueueBalanceOfPower() { }

	[Conditional("ENABLE_SUDDEN_DEATH_ALERTS")]
	private void QueueSuddenDeath() { }

	public void RemoveFromPlayerSelectedInGamePlaylist(AudioContainer musicTrack) { }

	public void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	public void StartFTUEPlaylist() { }

	public void StartInGamePlaylist() { }

	public void StartLobbylist() { }

	private void StartPlaylist(AudioContainer playlist, bool stopPrevious = true) { }

	public void UpdateMusicPlaylist() { }

}

