namespace Uncapped;

public class BugsnagCrashReporter : ICrashReporter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IEvent, Boolean> <>9__20_0; //Field offset: 0x8
		public static Func<IEvent, Boolean> <>9__20_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Subs>b__20_0(IEvent bugEvent) { }

		internal bool <Subs>b__20_1(IEvent bugEvent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public Func<CrashMetadata> metadataFunc; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal bool <RegisterDynamicMetadataEnricher>g__EnrichBugEvent|0(IEvent bugEvent) { }

	}

	[CompilerGenerated]
	private sealed class <get_AllowedVariables>d__34 : IEnumerable<Variable>, IEnumerable, IEnumerator<Variable>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Variable <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20

		private override Variable System.Collections.Generic.IEnumerator<Uncapped.Variable>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_AllowedVariables>d__34(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Variable> System.Collections.Generic.IEnumerable<Uncapped.Variable>.GetEnumerator() { }

		[DebuggerHidden]
		private override Variable System.Collections.Generic.IEnumerator<Uncapped.Variable>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const string DevelopmentReleaseStage = "development"; //Field offset: 0x0
	private const string EditorReleaseStage = "editor"; //Field offset: 0x0
	private const string LocalBuildReleaseStage = "local-build"; //Field offset: 0x0
	private const string ReleaseReleaseStage = "release"; //Field offset: 0x0
	private const string TestAutomationReleaseStage = "automated-test"; //Field offset: 0x0
	private const string WrapperNativeToManagedMethod = "at(wrapper managed-to-native)"; //Field offset: 0x0
	private const string BugsnagInternalErrorMethod = "BugsnagUnity.MainThreadDispatchBehaviour.Update()"; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Regex <SimExceptionStackTraceLineWithFileRegex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Regex <SimExceptionStackTraceLineWithoutFileRegex>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly Regex <SimAssertionRegex>k__BackingField; //Field offset: 0x10
	private static bool Enabled; //Field offset: 0x18
	private static bool FirstEventSent; //Field offset: 0x19
	private readonly Dictionary<CrashEnricherRegistrationToken, Func`2<IEvent, Boolean>> _registeredEnrichers; //Field offset: 0x10
	private CrashEnricherRegistrationToken _nextRegistrationToken; //Field offset: 0x18

	private static IEnumerable<Variable> AllowedVariables
	{
		[IteratorStateMachine(typeof(<get_AllowedVariables>d__34))]
		private get { } //Length: 80
	}

	private static Regex SimAssertionRegex
	{
		[CompilerGenerated]
		private get { } //Length: 84
	}

	private static Regex SimExceptionStackTraceLineWithFileRegex
	{
		[CompilerGenerated]
		private get { } //Length: 83
	}

	private static Regex SimExceptionStackTraceLineWithoutFileRegex
	{
		[CompilerGenerated]
		private get { } //Length: 84
	}

	private static BugsnagCrashReporter() { }

	public BugsnagCrashReporter() { }

	public void AddStaticMetadata(in CrashMetadata metadata) { }

	private static bool AddUserConfigToReport(IEvent bugEvent) { }

	private static void AddVariable(IEvent bugEvent, string sectionName, Variable variable) { }

	private static void AddVariables(IEvent bugEvent, IDType writerID) { }

	private static bool AddVariablesToReport(IEvent bugEvent) { }

	private static bool AssignCustomGroupingHash(IEvent bugEvent) { }

	private static bool CleanBugEvents(IEvent bugEvent) { }

	private static bool FlagFirstEvent(IEvent bugEvent) { }

	private static void FormatSimError(IError error) { }

	private static CrashMetadata GenerateUserConfigCrashMetadata() { }

	[IteratorStateMachine(typeof(<get_AllowedVariables>d__34))]
	private static IEnumerable<Variable> get_AllowedVariables() { }

	[CompilerGenerated]
	private static Regex get_SimAssertionRegex() { }

	[CompilerGenerated]
	private static Regex get_SimExceptionStackTraceLineWithFileRegex() { }

	[CompilerGenerated]
	private static Regex get_SimExceptionStackTraceLineWithoutFileRegex() { }

	private static string GetApiKey() { }

	private static string GetReleaseStage() { }

	public override void LeaveBreadcrumb(string message, Dictionary<String, Object> breadcrumbMetadata = null) { }

	private static void OnApplicationQuit() { }

	public override CrashEnricherRegistrationToken RegisterDynamicMetadataEnricher(Func<CrashMetadata> metadataFunc) { }

	public override void SendReport(Exception exception) { }

	public override void SetEnabled(bool enabled) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	private static void Subs() { }

	private override void Uncapped.ICrashReporter.AddStaticMetadata(in CrashMetadata metadata) { }

	public override void UnregisterDynamicMetadataEnricher(CrashEnricherRegistrationToken registrationToken) { }

}

