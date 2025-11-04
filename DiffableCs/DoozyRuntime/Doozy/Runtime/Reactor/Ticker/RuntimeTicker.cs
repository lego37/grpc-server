namespace Doozy.Runtime.Reactor.Ticker;

public class RuntimeTicker : SingletonBehaviour<RuntimeTicker>
{
	[ClearOnReload]
	private static TickService s_service; //Field offset: 0x0
	private static double s_elapsedTime; //Field offset: 0x8
	private static double s_lastTickTime; //Field offset: 0x10
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x20

	private bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public static TickService service
	{
		 get { } //Length: 823
	}

	private static float tickInterval
	{
		private get { } //Length: 31
	}

	public static float timeSinceStartup
	{
		 get { } //Length: 69
	}

	public RuntimeTicker() { }

	[CompilerGenerated]
	private bool get_initialized() { }

	public static TickService get_service() { }

	private static float get_tickInterval() { }

	public static float get_timeSinceStartup() { }

	private void Initialize() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	private static void ResetTime() { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	private void Update() { }

}

