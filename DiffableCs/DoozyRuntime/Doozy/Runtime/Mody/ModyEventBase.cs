namespace Doozy.Runtime.Mody;

public abstract class ModyEventBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ModyActionRunner> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Execute>b__9_0(ModyActionRunner r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ModyModule module; //Field offset: 0x10
		public string actionName; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <RunsAction>b__0(ModyActionRunner runner) { }

		internal bool <RunsAction>b__1(ModyActionRunner runner) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ModyModule module; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <RunsModule>b__0(ModyActionRunner runner) { }

	}

	public const string k_DefaultEventName = "Unnamed"; //Field offset: 0x0
	public string EventName; //Field offset: 0x10
	public List<ModyActionRunner> Runners; //Field offset: 0x18

	public override bool hasCallbacks
	{
		 get { } //Length: 69
	}

	public bool hasRunners
	{
		 get { } //Length: 69
	}

	protected ModyEventBase() { }

	protected ModyEventBase(string eventName) { }

	public override void Execute(Signal signal = null) { }

	public override bool get_hasCallbacks() { }

	public bool get_hasRunners() { }

	public bool RunsAction(ModyModule module, string actionName) { }

	public bool RunsModule(ModyModule module) { }

}

