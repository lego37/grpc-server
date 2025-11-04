namespace CommandTerminal;

public class Terminal : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__67 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public Terminal <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 284
		}

		[DebuggerHidden]
		public <ProcessUpdate>d__67(int <>1__state) { }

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

	[CompilerGenerated]
	private static CommandLog <Buffer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static CommandShell <Shell>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static CommandHistory <History>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static CommandAutocomplete <Autocomplete>k__BackingField; //Field offset: 0x18
	[Header("Window")]
	[Range(0, 1)]
	[SerializeField]
	private float MaxHeight; //Field offset: 0x20
	[Range(0, 1)]
	[SerializeField]
	private float SmallTerminalRatio; //Field offset: 0x24
	[Range(100, 1000)]
	[SerializeField]
	private float ToggleSpeed; //Field offset: 0x28
	[SerializeField]
	private string ToggleHotkey; //Field offset: 0x30
	[SerializeField]
	private string ToggleFullHotkey; //Field offset: 0x38
	[SerializeField]
	private int BufferSize; //Field offset: 0x40
	[Header("Input")]
	[SerializeField]
	private Font ConsoleFont; //Field offset: 0x48
	[SerializeField]
	private string InputCaret; //Field offset: 0x50
	[SerializeField]
	private bool ShowGUIButtons; //Field offset: 0x58
	[SerializeField]
	private bool RightAlignButtons; //Field offset: 0x59
	[Header("Theme")]
	[Range(0, 1)]
	[SerializeField]
	private float InputContrast; //Field offset: 0x5C
	[Range(0, 1)]
	[SerializeField]
	private float InputAlpha; //Field offset: 0x60
	[SerializeField]
	private Color BackgroundColor; //Field offset: 0x64
	[SerializeField]
	private Color ForegroundColor; //Field offset: 0x74
	[SerializeField]
	private Color ShellColor; //Field offset: 0x84
	[SerializeField]
	private Color InputColor; //Field offset: 0x94
	[SerializeField]
	private Color WarningColor; //Field offset: 0xA4
	[SerializeField]
	private Color ErrorColor; //Field offset: 0xB4
	private TerminalState state; //Field offset: 0xC4
	private bool input_fix; //Field offset: 0xC8
	private int move_cursor; //Field offset: 0xCC
	private bool initial_open; //Field offset: 0xD0
	private Rect window; //Field offset: 0xD4
	private float current_open_t; //Field offset: 0xE4
	private float open_target; //Field offset: 0xE8
	private float real_window_size; //Field offset: 0xEC
	private string command_text; //Field offset: 0xF0
	private string cached_command_text; //Field offset: 0xF8
	private Vector2 scroll_position; //Field offset: 0x100
	private GUIStyle window_style; //Field offset: 0x108
	private GUIStyle label_style; //Field offset: 0x110
	private GUIStyle input_style; //Field offset: 0x118
	private Texture2D background_texture; //Field offset: 0x120
	private Texture2D input_background_texture; //Field offset: 0x128
	[SerializeField]
	private InputActionReference _toggleInput; //Field offset: 0x130
	[SerializeField]
	private InputActionReference _toggleFullInput; //Field offset: 0x138
	private CoroutineHandle _processUpdateHandle; //Field offset: 0x140

	public private static CommandAutocomplete Autocomplete
	{
		[CompilerGenerated]
		 get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public private static CommandLog Buffer
	{
		[CompilerGenerated]
		 get { } //Length: 59
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public private static CommandHistory History
	{
		[CompilerGenerated]
		 get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public bool IsClosed
	{
		 get { } //Length: 33
	}

	public static bool IssuedError
	{
		 get { } //Length: 78
	}

	internal static CommandShell Shell
	{
		[CompilerGenerated]
		internal get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 151
	}

	public Terminal() { }

	public static void AddAutoCompleteCommand(string name, Action<CommandArg[]> proc, int min_args = 0, int max_args = -1, string help = "", string hint = null, CommandAutocomplete[] arg_autocompletes) { }

	public static void AddRepeatableAutoCompleteCommand(string name, Action<CommandArg[]> proc, int min_args, int max_args, string help, string hint, CommandAutocomplete repeatable_arg_autocomplete) { }

	private void CompleteCommand() { }

	private void DrawConsole(int Window2D) { }

	private void DrawGUIButtons() { }

	private void DrawLogs() { }

	private void EnterCommand() { }

	[CompilerGenerated]
	public static CommandAutocomplete get_Autocomplete() { }

	[CompilerGenerated]
	public static CommandLog get_Buffer() { }

	[CompilerGenerated]
	public static CommandHistory get_History() { }

	public bool get_IsClosed() { }

	public static bool get_IssuedError() { }

	[CompilerGenerated]
	internal static CommandShell get_Shell() { }

	private Color GetLogColor(TerminalLogType type) { }

	private void HandleOpenness() { }

	private void HandleUnityLog(string message, string stack_trace, LogType type) { }

	public void Init() { }

	public static void Log(string format, Object[] message) { }

	public static void Log(TerminalLogType type, string format, Object[] message) { }

	protected void OnDestroy() { }

	protected void OnGUI() { }

	private void OnToggleFullInput(CallbackContext _) { }

	private void OnToggleInput(CallbackContext _) { }

	private void PrintStringList(String[] strings, int format_width) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__67))]
	private IEnumerator<Single> ProcessUpdate() { }

	[CompilerGenerated]
	private static void set_Autocomplete(CommandAutocomplete value) { }

	[CompilerGenerated]
	private static void set_Buffer(CommandLog value) { }

	[CompilerGenerated]
	private static void set_History(CommandHistory value) { }

	[CompilerGenerated]
	private static void set_Shell(CommandShell value) { }

	public void SetState(TerminalState new_state) { }

	private void SetupInput() { }

	private void SetupLabels() { }

	private void SetupWindow() { }

	public void ToggleState(TerminalState new_state) { }

}

