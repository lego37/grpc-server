namespace BugsnagUnity.Payload;

public class Error : Dictionary<String, Object>, IError
{
	private const string ANDROID_JAVA_EXCEPTION_CLASS = "AndroidJavaException"; //Field offset: 0x0
	private const string ERROR_CLASS_MESSAGE_PATTERN = "^(?<errorClass>\S+):\s+(?<message>.*)"; //Field offset: 0x0
	private const string NATIVE_ANDROID_ERROR_CLASS = "java.lang.Error"; //Field offset: 0x0
	private const string NATIVE_ANDROID_MESSAGE_PATTERN = "signal \d+ \(SIG\w+\)"; //Field offset: 0x0
	private const string ERROR_CLASS_KEY = "errorClass"; //Field offset: 0x0
	private const string MESSAGE_KEY = "message"; //Field offset: 0x0
	private const string STACKTRACE_KEY = "stacktrace"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly HandledState <HandledState>k__BackingField; //Field offset: 0x50
	internal bool IsAndroidJavaException; //Field offset: 0x58

	private List<IStackframe> _stacktrace
	{
		private get { } //Length: 245
		private set { } //Length: 101
	}

	public override string ErrorClass
	{
		 get { } //Length: 208
		 set { } //Length: 101
	}

	public override string ErrorMessage
	{
		 get { } //Length: 208
		 set { } //Length: 101
	}

	internal HandledState HandledState
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override List<IStackframe> Stacktrace
	{
		 get { } //Length: 245
	}

	public override string Type
	{
		 get { } //Length: 49
	}

	internal Error(Dictionary<String, Object> data) { }

	internal Error(string errorClass, string message, StackTraceLine[] stackTrace) { }

	internal Error(string errorClass, string message, IStackframe[] stackTrace, HandledState handledState, bool isAndroidJavaException) { }

	internal static Error FromStringInfo(string name, string message, string stacktrace) { }

	internal static Error FromSystemException(Exception exception, string stackTrace) { }

	internal static Error FromSystemException(Exception exception, StackFrame[] alternativeStackTrace) { }

	public static Error FromUnityLogMessage(UnityLogMessage logMessage, StackFrame[] fallbackStackFrames, Severity severity, bool forceUnhandled) { }

	public static Error FromUnityLogMessage(UnityLogMessage logMessage, StackFrame[] stackFrames, Severity severity) { }

	private List<IStackframe> get__stacktrace() { }

	public override string get_ErrorClass() { }

	public override string get_ErrorMessage() { }

	[CompilerGenerated]
	internal HandledState get_HandledState() { }

	public override List<IStackframe> get_Stacktrace() { }

	public override string get_Type() { }

	private static String[] ProcessAndroidError(string originalMessage) { }

	private void set__stacktrace(List<IStackframe> value) { }

	public override void set_ErrorClass(string value) { }

	public override void set_ErrorMessage(string value) { }

	public static bool ShouldSend(Exception exception) { }

	public static bool ShouldSend(UnityLogMessage logMessage) { }

}

