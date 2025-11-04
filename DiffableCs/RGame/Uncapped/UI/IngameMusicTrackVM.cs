namespace Uncapped.UI;

public class IngameMusicTrackVM : ViewModel<IngameMusicTrackModel>, IInjectGameDependencies
{
	[CompilerGenerated]
	private sealed class <PreviewProgressCoroutine>d__37 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public IngameMusicTrackVM <>4__this; //Field offset: 0x18
		public PlaybackContextHandle context; //Field offset: 0x20

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <PreviewProgressCoroutine>d__37(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private AudioOwner _audioOwner; //Field offset: 0x58
	private MusicManager _musicManager; //Field offset: 0x60
	private IAudioManager _audioManager; //Field offset: 0x68
	private AudioSourceManager _audioSourceManager; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78
	private CoroutineHandle _previewCoroutineHandle; //Field offset: 0x80
	private LocalizedString _name; //Field offset: 0x88
	private IntKey<FactionType> _faction; //Field offset: 0x90
	private TimeSpan _length; //Field offset: 0x98
	private float _previewProgress; //Field offset: 0xA0
	private bool _isPreviewing; //Field offset: 0xA4
	private bool _isSelected; //Field offset: 0xA5

	public private IntKey<FactionType> Faction
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool IsPreviewing
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsSelected
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private TimeSpan Length
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public private LocalizedString Name
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private float PreviewProgress
	{
		 get { } //Length: 9
		private set { } //Length: 137
	}

	public IngameMusicTrackVM() { }

	public virtual void Create() { }

	public virtual void Destroy() { }

	public IntKey<FactionType> get_Faction() { }

	public bool get_IsPreviewing() { }

	public bool get_IsSelected() { }

	public TimeSpan get_Length() { }

	public LocalizedString get_Name() { }

	public float get_PreviewProgress() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	public void OnEndPreviewMusicTrack() { }

	public void OnMusicTrackSelectionChanged(bool isSelected) { }

	public void OnStartPreviewMusicTrack() { }

	[IteratorStateMachine(typeof(<PreviewProgressCoroutine>d__37))]
	private IEnumerator<Single> PreviewProgressCoroutine(PlaybackContextHandle context) { }

	public void QuickPreviewMusicTrack() { }

	protected virtual void RefreshViewModel() { }

	public void ResetMusicSelection() { }

	private void set_Faction(IntKey<FactionType> value) { }

	private void set_IsPreviewing(bool value) { }

	private void set_IsSelected(bool value) { }

	private void set_Length(TimeSpan value) { }

	private void set_Name(LocalizedString value) { }

	private void set_PreviewProgress(float value) { }

}

