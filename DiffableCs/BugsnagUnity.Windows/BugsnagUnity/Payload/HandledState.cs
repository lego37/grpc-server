namespace BugsnagUnity.Payload;

internal class HandledState : Dictionary<String, Object>
{
	private class SeverityReason : Dictionary<String, Object>
	{

		private SeverityReason(string type, IDictionary<String, String> attributes) { }

		internal static SeverityReason ForCallbackSpecifiedSeverity() { }

		internal static SeverityReason ForHandledException() { }

		internal static SeverityReason ForUnhandledException() { }

		internal static SeverityReason ForUserSpecifiedSeverity() { }

	}

	[CompilerGenerated]
	private readonly Severity <Severity>k__BackingField; //Field offset: 0x50

	internal bool Handled
	{
		internal get { } //Length: 240
		internal set { } //Length: 142
	}

	internal Severity Severity
	{
		[CompilerGenerated]
		internal get { } //Length: 4
	}

	private HandledState(bool handled, Severity severity, SeverityReason reason) { }

	internal static HandledState ForCallbackSpecifiedSeverity(Severity severity, HandledState previousSeverity) { }

	internal static HandledState ForHandledException() { }

	internal static HandledState ForLoggedException() { }

	internal static HandledState ForUnhandledException() { }

	internal static HandledState ForUnityLogMessage(Severity severity) { }

	internal static HandledState ForUserSpecifiedSeverity(Severity severity) { }

	internal bool get_Handled() { }

	[CompilerGenerated]
	internal Severity get_Severity() { }

	internal void set_Handled(bool value) { }

}

