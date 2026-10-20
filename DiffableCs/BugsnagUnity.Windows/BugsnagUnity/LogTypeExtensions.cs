namespace BugsnagUnity;

[Extension]
internal static class LogTypeExtensions
{
	private class LogTypeComparer : IEqualityComparer<LogType>
	{

		public LogTypeComparer() { }

		public override bool Equals(LogType x, LogType y) { }

		public override int GetHashCode(LogType obj) { }

	}

	[CompilerGenerated]
	private static readonly Dictionary<LogType, Int32> <LogTypeMapping>k__BackingField; //Field offset: 0x0

	private static Dictionary<LogType, Int32> LogTypeMapping
	{
		[CompilerGenerated]
		private get { } //Length: 83
	}

	private static LogTypeExtensions() { }

	[CompilerGenerated]
	private static Dictionary<LogType, Int32> get_LogTypeMapping() { }

	[Extension]
	internal static bool IsGreaterThanOrEqualTo(LogType logType, LogType log) { }

}

