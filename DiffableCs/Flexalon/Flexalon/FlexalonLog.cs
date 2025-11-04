namespace Flexalon;

internal class FlexalonLog
{

	public FlexalonLog() { }

	[Conditional("FLEXALON_LOG")]
	public static void Log(string message) { }

	[Conditional("FLEXALON_LOG")]
	public static void Log(string message, FlexalonNode node) { }

	[Conditional("FLEXALON_LOG")]
	public static void Log(string message, FlexalonNode node, Object[] values) { }

}

