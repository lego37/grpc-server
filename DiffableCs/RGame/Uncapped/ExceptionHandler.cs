namespace Uncapped;

public class ExceptionHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <CheckReceivedException>d__11 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public ExceptionHandler <>4__this; //Field offset: 0x18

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
		public <CheckReceivedException>d__11(int <>1__state) { }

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

	private struct DisplayConfiguration
	{
		public LocalizedString Title; //Field offset: 0x0
		public LocalizedString Description; //Field offset: 0x8

	}

	private class ExceptionInterceptionLogHandler : ILogHandler
	{
		private ILogHandler _oldLogHandler; //Field offset: 0x10
		[CompilerGenerated]
		private Exception <FirstReceivedException>k__BackingField; //Field offset: 0x18

		public private Exception FirstReceivedException
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public ExceptionInterceptionLogHandler(ILogHandler oldLogHandler) { }

		[CompilerGenerated]
		public Exception get_FirstReceivedException() { }

		public override void LogException(Exception exception, object context) { }

		public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

		public void Reset() { }

		[CompilerGenerated]
		private void set_FirstReceivedException(Exception value) { }

	}

	private static ExceptionInterceptionLogHandler LogHandler; //Field offset: 0x0
	[SerializeField]
	private GameObject _exceptionUI; //Field offset: 0x20
	[SerializeField]
	private GameObject _continueUI; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _titleText; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _descriptionText; //Field offset: 0x38
	[SerializeField]
	private DisplayConfiguration _defaultConfiguration; //Field offset: 0x40
	[SerializeField]
	private DisplayConfiguration _failedSimDllLoadConfiguration; //Field offset: 0x50

	private bool AllowContinue
	{
		private get { } //Length: 3
	}

	public ExceptionHandler() { }

	[IteratorStateMachine(typeof(<CheckReceivedException>d__11))]
	private IEnumerator<Single> CheckReceivedException() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	private static void Create() { }

	private bool get_AllowContinue() { }

	private DisplayConfiguration GetDisplayConfiguration(Exception exceptionType) { }

	public void OnContinue() { }

	public void OnQuit() { }

	protected void Start() { }

}

