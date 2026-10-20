namespace Doozy.Runtime.Nody.Nodes;

[NodyMenuPath("Time", "TimeScale")]
public sealed class TimeScaleNode : SimpleNode
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static PropertySetter<Single> <>9__13_0; //Field offset: 0x8
		public static PropertyGetter<Single> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <StartTimer>b__13_0(float value) { }

		internal float <StartTimer>b__13_1() { }

	}

	[CompilerGenerated]
	private FloatReaction <timeScaleReaction>k__BackingField; //Field offset: 0xB0
	public float TargetValue; //Field offset: 0xB8
	public bool AnimateValue; //Field offset: 0xBC
	public float AnimationDuration; //Field offset: 0xC0
	public Ease AnimationEase; //Field offset: 0xC4
	public bool WaitForAnimationToFinish; //Field offset: 0xC8

	public static string timescaleAnimationId
	{
		 get { } //Length: 49
	}

	public private FloatReaction timeScaleReaction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public TimeScaleNode() { }

	[CompilerGenerated]
	private void <StartTimer>b__13_2() { }

	public static string get_timescaleAnimationId() { }

	[CompilerGenerated]
	public FloatReaction get_timeScaleReaction() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	[CompilerGenerated]
	private void set_timeScaleReaction(FloatReaction value) { }

	private void StartTimer() { }

	private void StopTimer() { }

}

