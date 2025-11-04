namespace BugsnagUnity;

internal class Time
{
	private static object _swLock; //Field offset: 0x0
	private static Stopwatch _sw; //Field offset: 0x8

	internal static double ElapsedSeconds
	{
		internal get { } //Length: 157
	}

	internal static Stopwatch Timer
	{
		internal get { } //Length: 687
	}

	private static Time() { }

	public Time() { }

	internal static double get_ElapsedSeconds() { }

	internal static Stopwatch get_Timer() { }

}

