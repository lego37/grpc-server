namespace Doozy.Runtime.Signals;

[Extension]
internal static class SignalPool
{
	[CompilerGenerated]
	private static HashSet<Signal> <pool>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <initialized>k__BackingField; //Field offset: 0x8

	[ClearOnReload(False)]
	private static bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 60
		[CompilerGenerated]
		private set { } //Length: 65
	}

	private static HashSet<Signal> pool
	{
		[CompilerGenerated]
		private get { } //Length: 59
		[CompilerGenerated]
		private set { } //Length: 151
	}

	[Extension]
	public static void AddToPool(T signal) { }

	public static T Get() { }

	[CompilerGenerated]
	private static bool get_initialized() { }

	[CompilerGenerated]
	private static HashSet<Signal> get_pool() { }

	[ExecuteOnReload]
	private static void Initialize() { }

	[CompilerGenerated]
	private static void set_initialized(bool value) { }

	[CompilerGenerated]
	private static void set_pool(HashSet<Signal> value) { }

}

