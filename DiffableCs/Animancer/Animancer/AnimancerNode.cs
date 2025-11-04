namespace Animancer;

public abstract class AnimancerNode : Key, IUpdatable, IListItem, IEnumerable<AnimancerState>, IEnumerable, IEnumerator, IPlayableWrapper, ICopyable<AnimancerNode>
{
	[CompilerGenerated]
	private static bool <ApplyParentAnimatorIK>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <ApplyParentFootIK>k__BackingField; //Field offset: 0x1
	protected private Playable _Playable; //Field offset: 0x18
	private AnimancerPlayable _Root; //Field offset: 0x28
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x30
	private float _Weight; //Field offset: 0x34
	private bool _IsWeightDirty; //Field offset: 0x38
	[CompilerGenerated]
	private float <TargetWeight>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private float <FadeSpeed>k__BackingField; //Field offset: 0x40
	private float _Speed; //Field offset: 0x44

	public override bool ApplyAnimatorIK
	{
		 get { } //Length: 136
		 set { } //Length: 122
	}

	public override bool ApplyFootIK
	{
		 get { } //Length: 136
		 set { } //Length: 122
	}

	public static bool ApplyParentAnimatorIK
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		 set { } //Length: 88
	}

	public static bool ApplyParentFootIK
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		 set { } //Length: 89
	}

	public override int ChildCount
	{
		 get { } //Length: 3
	}

	public float EffectiveSpeed
	{
		 get { } //Length: 35
		 set { } //Length: 52
	}

	public float EffectiveWeight
	{
		 get { } //Length: 379
	}

	public float FadeSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public internal int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public bool IsValid
	{
		 get { } //Length: 67
	}

	public override bool KeepChildrenConnected
	{
		 get { } //Length: 3
	}

	public abstract AnimancerLayer Layer
	{
		 get { } //Length: 0
	}

	public abstract IPlayableWrapper Parent
	{
		 get { } //Length: 0
	}

	private float ParentEffectiveSpeed
	{
		private get { } //Length: 409
	}

	public override Playable Playable
	{
		 get { } //Length: 11
	}

	public internal AnimancerPlayable Root
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public override float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 151
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 3
	}

	public float TargetWeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public override float Weight
	{
		 get { } //Length: 6
		 set { } //Length: 48
	}

	private static AnimancerNode() { }

	protected AnimancerNode() { }

	private override void Animancer.ICopyable<Animancer.AnimancerNode>.CopyFrom(AnimancerNode copyFrom) { }

	private override AnimancerNode Animancer.IPlayableWrapper.GetChild(int index) { }

	private override void Animancer.IUpdatable.Update() { }

	public void AppendDescription(StringBuilder text, string separator = "
") { }

	protected override void AppendDetails(StringBuilder text, string separator) { }

	public static void AppendIKDetails(StringBuilder text, string separator, IPlayableWrapper node) { }

	private void ApplyConnectedState(IPlayableWrapper parent) { }

	public void ApplyWeight() { }

	internal void ConnectAllChildrenToGraph() { }

	internal void ConnectToGraph() { }

	public override void CopyIKFlags(AnimancerNode copyFrom) { }

	public override void CreatePlayable() { }

	protected abstract void CreatePlayable(out Playable playable) { }

	public void DestroyPlayable() { }

	internal void DisconnectFromGraph() { }

	internal void DisconnectWeightlessChildrenFromGraph() { }

	public override bool get_ApplyAnimatorIK() { }

	public override bool get_ApplyFootIK() { }

	[CompilerGenerated]
	public static bool get_ApplyParentAnimatorIK() { }

	[CompilerGenerated]
	public static bool get_ApplyParentFootIK() { }

	public override int get_ChildCount() { }

	public float get_EffectiveSpeed() { }

	public float get_EffectiveWeight() { }

	[CompilerGenerated]
	public float get_FadeSpeed() { }

	[CompilerGenerated]
	public int get_Index() { }

	public bool get_IsValid() { }

	public override bool get_KeepChildrenConnected() { }

	public abstract AnimancerLayer get_Layer() { }

	public abstract IPlayableWrapper get_Parent() { }

	private float get_ParentEffectiveSpeed() { }

	public override Playable get_Playable() { }

	public AnimancerPlayable get_Root() { }

	public override float get_Speed() { }

	[CompilerGenerated]
	public float get_TargetWeight() { }

	public override float get_Weight() { }

	public override AnimancerState GetChild(int index) { }

	public string GetDescription(string separator = "
") { }

	public override FastEnumerator<AnimancerState> GetEnumerator() { }

	public abstract bool IsPlayingAndNotEnding() { }

	protected private override void OnAddChild(AnimancerState state) { }

	protected void OnAddChild(IList<AnimancerState> states, AnimancerState state) { }

	protected private override void OnRemoveChild(AnimancerState state) { }

	protected private abstract void OnStartFade() { }

	public override void RecreatePlayable() { }

	public void RecreatePlayableRecursive() { }

	protected void RequireUpdate() { }

	public override void set_ApplyAnimatorIK(bool value) { }

	public override void set_ApplyFootIK(bool value) { }

	[CompilerGenerated]
	public static void set_ApplyParentAnimatorIK(bool value) { }

	[CompilerGenerated]
	public static void set_ApplyParentFootIK(bool value) { }

	public void set_EffectiveSpeed(float value) { }

	[CompilerGenerated]
	public void set_FadeSpeed(float value) { }

	[CompilerGenerated]
	internal void set_Index(int value) { }

	internal void set_Root(AnimancerPlayable value) { }

	public override void set_Speed(float value) { }

	[CompilerGenerated]
	public void set_TargetWeight(float value) { }

	public void set_Weight(float value) { }

	[Conditional("UNITY_ASSERTIONS")]
	public void SetDebugName(string name) { }

	public void SetWeight(float value) { }

	protected private void SetWeightDirty() { }

	public void StartFade(float targetWeight, float fadeDuration) { }

	public void StartFade(float targetWeight) { }

	public override void Stop() { }

	private override IEnumerator<AnimancerState> System.Collections.Generic.IEnumerable<Animancer.AnimancerState>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override bool System.Collections.IEnumerator.MoveNext() { }

	private override void System.Collections.IEnumerator.Reset() { }

	public virtual string ToString() { }

	protected private override void Update(out bool needsMoreUpdates) { }

	private void UpdateFade(out bool needsMoreUpdates) { }

}

