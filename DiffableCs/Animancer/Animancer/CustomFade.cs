namespace Animancer;

public abstract class CustomFade : Key, IUpdatable, IListItem
{
	private class Curve : CustomFade
	{
		private AnimationCurve _Curve; //Field offset: 0x48

		public Curve() { }

		public static Curve Acquire(AnimationCurve curve) { }

		protected virtual float CalculateWeight(float progress) { }

		protected virtual void Release() { }

	}

	private class Delegate : CustomFade
	{
		private Func<Single, Single> _CalculateWeight; //Field offset: 0x48

		public Delegate() { }

		public static Delegate Acquire(Func<Single, Single> calculateWeight) { }

		protected virtual float CalculateWeight(float progress) { }

		protected virtual void Release() { }

	}

	[IsReadOnly]
	private struct NodeWeight
	{
		public readonly AnimancerNode Node; //Field offset: 0x0
		public readonly float StartingWeight; //Field offset: 0x8

		public NodeWeight(AnimancerNode node) { }

	}

	private float _Time; //Field offset: 0x18
	private float _FadeSpeed; //Field offset: 0x1C
	private NodeWeight _Target; //Field offset: 0x20
	private AnimancerLayer _Layer; //Field offset: 0x30
	private int _CommandCount; //Field offset: 0x38
	private readonly List<NodeWeight> FadeOutNodes; //Field offset: 0x40

	protected CustomFade() { }

	private override void Animancer.IUpdatable.Update() { }

	public static void Apply(AnimancerState state, Function function) { }

	public static void Apply(AnimancerPlayable animancer, Function function) { }

	public static void Apply(AnimancerComponent animancer, Function function) { }

	public static void Apply(AnimancerNode node, Func<Single, Single> calculateWeight) { }

	public static void Apply(AnimancerState state, Func<Single, Single> calculateWeight) { }

	public static void Apply(AnimancerPlayable animancer, Func<Single, Single> calculateWeight) { }

	public static void Apply(AnimancerComponent animancer, Func<Single, Single> calculateWeight) { }

	public static void Apply(AnimancerNode node, AnimationCurve curve) { }

	public static void Apply(AnimancerState state, AnimationCurve curve) { }

	public static void Apply(AnimancerPlayable animancer, AnimationCurve curve) { }

	public static void Apply(AnimancerComponent animancer, AnimationCurve curve) { }

	protected void Apply(AnimancerNode node) { }

	public static void Apply(AnimancerNode node, Function function) { }

	protected void Apply(AnimancerState state) { }

	protected abstract float CalculateWeight(float progress) { }

	private static void ForceFinishFade(AnimancerNode node) { }

	protected abstract void Release() { }

}

