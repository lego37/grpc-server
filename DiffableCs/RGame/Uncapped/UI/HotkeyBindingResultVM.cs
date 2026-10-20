namespace Uncapped.UI;

public class HotkeyBindingResultVM : ViewModel<HotkeyBindingResultModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <StartCountdown>d__40 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public int countdownValue; //Field offset: 0x18
		public HotkeyBindingResultVM <>4__this; //Field offset: 0x20
		private int <currentTime>5__2; //Field offset: 0x28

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
		public <StartCountdown>d__40(int <>1__state) { }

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

	[SerializeField]
	private int _confirmPromptCountDown; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private CoroutineHandle _countdownHandle; //Field offset: 0x68
	private BindResultType _bindResultType; //Field offset: 0x6C
	private string _targetHotkeyDisplayName; //Field offset: 0x70
	private IntKey<InputActionPanelMapping> _targetHotkeyIntKey; //Field offset: 0x78
	private IntKey<InputActionPanelMapping> _conflictHotkeyIntKey; //Field offset: 0x7C
	private bool _showBindConfirmation; //Field offset: 0x80
	private bool _showConflictBindConfirmation; //Field offset: 0x81
	private bool _showNonConflictBindConfirmation; //Field offset: 0x82
	private bool _hasUnboundHotkey; //Field offset: 0x83

	public private BindResultType BindResultType
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private IntKey<InputActionPanelMapping> ConflictHotkeyIntKey
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private bool HasUnboundHotkey
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowBindConfirmation
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowConflictBindConfirmation
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowNonConflictBindConfirmation
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private string TargetHotkeyDisplayName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private IntKey<InputActionPanelMapping> TargetHotkeyIntKey
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public HotkeyBindingResultVM() { }

	private void FinishPromptFadeCountdown() { }

	public BindResultType get_BindResultType() { }

	public IntKey<InputActionPanelMapping> get_ConflictHotkeyIntKey() { }

	public bool get_HasUnboundHotkey() { }

	public bool get_ShowBindConfirmation() { }

	public bool get_ShowConflictBindConfirmation() { }

	public bool get_ShowNonConflictBindConfirmation() { }

	public string get_TargetHotkeyDisplayName() { }

	public IntKey<InputActionPanelMapping> get_TargetHotkeyIntKey() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_BindResultType(BindResultType value) { }

	private void set_ConflictHotkeyIntKey(IntKey<InputActionPanelMapping> value) { }

	private void set_HasUnboundHotkey(bool value) { }

	private void set_ShowBindConfirmation(bool value) { }

	private void set_ShowConflictBindConfirmation(bool value) { }

	private void set_ShowNonConflictBindConfirmation(bool value) { }

	private void set_TargetHotkeyDisplayName(string value) { }

	private void set_TargetHotkeyIntKey(IntKey<InputActionPanelMapping> value) { }

	private void ShowBindResultUI(HotkeyBindingResultModel result) { }

	[IteratorStateMachine(typeof(<StartCountdown>d__40))]
	private IEnumerator<Single> StartCountdown(int countdownValue) { }

}

