namespace Doozy.Runtime.Reactor.Ticker;

public class TickService
{
	[CompilerGenerated]
	private float <tickInterval>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <fps>k__BackingField; //Field offset: 0x14
	private readonly List<IUseTickService> m_Targets; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<IUseTickService> <safeTargets>k__BackingField; //Field offset: 0x20
	public UnityAction OnTick; //Field offset: 0x28

	public private int fps
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool hasRegisteredTargets
	{
		 get { } //Length: 69
	}

	public static int maxFPS
	{
		 get { } //Length: 6
	}

	public static int minFPS
	{
		 get { } //Length: 6
	}

	public int registeredTargetsCount
	{
		 get { } //Length: 65
	}

	private List<IUseTickService> safeTargets
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public private float tickInterval
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public TickService(int fps) { }

	[CompilerGenerated]
	public int get_fps() { }

	public bool get_hasRegisteredTargets() { }

	public static int get_maxFPS() { }

	public static int get_minFPS() { }

	public int get_registeredTargetsCount() { }

	[CompilerGenerated]
	private List<IUseTickService> get_safeTargets() { }

	[CompilerGenerated]
	public float get_tickInterval() { }

	public void Register(IUseTickService target) { }

	[CompilerGenerated]
	private void set_fps(int value) { }

	[CompilerGenerated]
	private void set_tickInterval(float value) { }

	public void SetFPS(int value) { }

	public void SetFPS(FPS value) { }

	public void Tick() { }

	public void Unregister(IUseTickService target) { }

}

