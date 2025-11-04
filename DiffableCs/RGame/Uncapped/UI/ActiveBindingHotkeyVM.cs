namespace Uncapped.UI;

public class ActiveBindingHotkeyVM : ViewModel<ActiveBindingHotkeyModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public ActiveBindingHotkeyVM <>4__this; //Field offset: 0x10
		public IntKey<InputActionPanelMapping> inputActionIntKey; //Field offset: 0x18
		public int startIndex; //Field offset: 0x1C
		public int endIndex; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <RequestHotkeyBinding>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <DoBindingWhenReady>d__25 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Action doBinding; //Field offset: 0x18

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
		public <DoBindingWhenReady>d__25(int <>1__state) { }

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

	private SignalRouter _signalRouter; //Field offset: 0x58
	private InputBindManager _inputBindManager; //Field offset: 0x60
	private IntKey<InputActionPanelMapping> _bindPromptHotkeyIntKey; //Field offset: 0x68
	private bool _isPromptActive; //Field offset: 0x6C
	private bool _isInvalidKeybindPromptActive; //Field offset: 0x6D
	private string _invalidInputKeyName; //Field offset: 0x70

	public private IntKey<InputActionPanelMapping> BindPromptHotkeyIntKey
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private string InvalidInputKeyName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private bool IsInvalidKeybindPromptActive
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsPromptActive
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public ActiveBindingHotkeyVM() { }

	private void ActivateHotkeyBindPrompt(HotkeyBindingItemModel itemModel) { }

	private void ActivateInvalidKeyBindPrompt(InvalidKeyBindRequestSignal signal) { }

	public void DeactivateHotkeyBindPrompt() { }

	[IteratorStateMachine(typeof(<DoBindingWhenReady>d__25))]
	private IEnumerator<Single> DoBindingWhenReady(Action doBinding) { }

	public IntKey<InputActionPanelMapping> get_BindPromptHotkeyIntKey() { }

	public string get_InvalidInputKeyName() { }

	public bool get_IsInvalidKeybindPromptActive() { }

	public bool get_IsPromptActive() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void KeyBindComplete() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void RequestHotkeyBinding(IntKey<InputActionPanelMapping> inputActionIntKey, int startIndex, int endIndex) { }

	private void set_BindPromptHotkeyIntKey(IntKey<InputActionPanelMapping> value) { }

	private void set_InvalidInputKeyName(string value) { }

	private void set_IsInvalidKeybindPromptActive(bool value) { }

	private void set_IsPromptActive(bool value) { }

}

