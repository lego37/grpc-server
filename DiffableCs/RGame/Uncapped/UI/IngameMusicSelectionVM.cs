namespace Uncapped.UI;

public class IngameMusicSelectionVM : ViewModel, IInjectMenuDependencies, IInjectGameDependencies, IResetOptionItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IngameMusicTrackVM, Boolean> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnMusicTrackFilterChanged>b__28_0(IngameMusicTrackVM musicItem) { }

	}

	private IUIObjectPool _pool; //Field offset: 0x50
	private MusicManager _musicManager; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private List<IngameMusicTrackVM> _musicTrackItems; //Field offset: 0x68
	private bool _hasPausedMusic; //Field offset: 0x70
	private MusicFactionFilter _selectedFaction; //Field offset: 0x74
	[SerializeField]
	private RectTransform _musicTrackItemContainer; //Field offset: 0x78
	private int _selectedMusicTrackCount; //Field offset: 0x80
	private int _displayMusicTrackCount; //Field offset: 0x84
	private Enum _selectedFactionFilter; //Field offset: 0x88

	public private int DisplayMusicTrackCount
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private Enum SelectedFactionFilter
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private int SelectedMusicTrackCount
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public IngameMusicSelectionVM() { }

	private void ClearGrid() { }

	private void ClearMusicPreview() { }

	public int get_DisplayMusicTrackCount() { }

	public Enum get_SelectedFactionFilter() { }

	public int get_SelectedMusicTrackCount() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	public void OnMusicTrackFilterChanged(int index) { }

	private void OnPlayerMusicSelectionChanged(PlayerMusicSelectionChangedSignal _) { }

	private void OnPreviewMusicChanged(PreviewMusicTrackChangedSignal signal) { }

	public virtual void Release() { }

	public override bool RequiresClientRestart() { }

	public override void ResetSetting() { }

	private void set_DisplayMusicTrackCount(int value) { }

	private void set_SelectedFactionFilter(Enum value) { }

	private void set_SelectedMusicTrackCount(int value) { }

	private void StopOtherMusicPreview(IngameMusicTrackVM curentPreview) { }

}

