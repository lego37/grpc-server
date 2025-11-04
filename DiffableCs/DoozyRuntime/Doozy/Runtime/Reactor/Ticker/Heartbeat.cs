namespace Doozy.Runtime.Reactor.Ticker;

public abstract class Heartbeat : IUseTickService
{
	[CompilerGenerated]
	private bool <isActive>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private double <lastUpdateTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ReactionCallback <onTickCallback>k__BackingField; //Field offset: 0x20

	public double deltaTime
	{
		 get { } //Length: 96
	}

	public private bool isActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public double lastUpdateTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public internal ReactionCallback onTickCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public override double timeSinceStartup
	{
		 get { } //Length: 4
	}

	protected Heartbeat(ReactionCallback onTickCallback) { }

	public double get_deltaTime() { }

	[CompilerGenerated]
	public bool get_isActive() { }

	[CompilerGenerated]
	public double get_lastUpdateTime() { }

	[CompilerGenerated]
	public ReactionCallback get_onTickCallback() { }

	public override double get_timeSinceStartup() { }

	public override void RegisterToTickService() { }

	[CompilerGenerated]
	private void set_isActive(bool value) { }

	[CompilerGenerated]
	public void set_lastUpdateTime(double value) { }

	[CompilerGenerated]
	internal void set_onTickCallback(ReactionCallback value) { }

	public override void Tick() { }

	public override void UnregisterFromTickService() { }

}

