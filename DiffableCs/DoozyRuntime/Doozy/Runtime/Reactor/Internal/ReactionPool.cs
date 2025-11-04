namespace Doozy.Runtime.Reactor.Internal;

[Extension]
public static class ReactionPool
{
	[CompilerGenerated]
	private static List<Reaction> <pool>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <initialized>k__BackingField; //Field offset: 0x8

	private static bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 89
	}

	public private static List<Reaction> pool
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	private static ReactionPool() { }

	[Extension]
	public static void AddToPool(T reaction) { }

	public static T Get() { }

	[CompilerGenerated]
	private static bool get_initialized() { }

	[CompilerGenerated]
	public static List<Reaction> get_pool() { }

	private static void Initialize() { }

	[CompilerGenerated]
	private static void set_initialized(bool value) { }

	[CompilerGenerated]
	private static void set_pool(List<Reaction> value) { }

}

