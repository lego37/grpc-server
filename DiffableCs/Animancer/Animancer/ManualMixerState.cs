namespace Animancer;

public class ManualMixerState : AnimancerState, ICopyable<ManualMixerState>
{
	internal interface ITransition : ITransition<ManualMixerState>, ITransition, IHasKey, IPolymorphic
	{

	}

	internal interface ITransition2D : ITransition<MixerState`1<Vector2>>, ITransition, IHasKey, IPolymorphic
	{

	}

	[CompilerGenerated]
	private static int <DefaultChildCapacity>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <SynchronizeNewChildren>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private static float <MinimumSynchronizeChildrenWeight>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AnimancerState[] <ChildStates>k__BackingField; //Field offset: 0x80
	private int _ChildCount; //Field offset: 0x88
	[CompilerGenerated]
	private bool <WeightsAreDirty>k__BackingField; //Field offset: 0x8C
	private List<AnimancerState> _SynchronizedChildren; //Field offset: 0x90
	private bool _ApplyAnimatorIK; //Field offset: 0x98
	private bool _ApplyFootIK; //Field offset: 0x99

	public virtual bool ApplyAnimatorIK
	{
		 get { } //Length: 8
		 set { } //Length: 14
	}

	public virtual bool ApplyFootIK
	{
		 get { } //Length: 8
		 set { } //Length: 14
	}

	public virtual Vector3 AverageVelocity
	{
		 get { } //Length: 311
	}

	public int ChildCapacity
	{
		 get { } //Length: 29
		 set { } //Length: 1020
	}

	public virtual int ChildCount
	{
		 get { } //Length: 7
	}

	protected private AnimancerState[] ChildStates
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public virtual AnimationClip Clip
	{
		 get { } //Length: 3
	}

	public static int DefaultChildCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		 set { } //Length: 87
	}

	public virtual bool IsLooping
	{
		 get { } //Length: 127
	}

	public virtual bool KeepChildrenConnected
	{
		 get { } //Length: 3
	}

	public virtual float Length
	{
		 get { } //Length: 568
	}

	public static float MinimumSynchronizeChildrenWeight
	{
		[CompilerGenerated]
		 get { } //Length: 85
		[CompilerGenerated]
		 set { } //Length: 98
	}

	protected override int ParameterCount
	{
		 get { } //Length: 3
	}

	public virtual double RawTime
	{
		 get { } //Length: 596
		 set { } //Length: 303
	}

	public int SynchronizedChildCount
	{
		 get { } //Length: 69
	}

	public AnimancerState[] SynchronizedChildren
	{
		 get { } //Length: 144
		 set { } //Length: 348
	}

	public static bool SynchronizeNewChildren
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		 set { } //Length: 89
	}

	public bool WeightsAreDirty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private static ManualMixerState() { }

	public ManualMixerState() { }

	public void Add(AnimancerState state) { }

	public ClipState Add(AnimationClip clip) { }

	public AnimancerState Add(ITransition transition) { }

	public AnimancerState Add(object child) { }

	public void AddRange(IList<AnimationClip> clips) { }

	public void AddRange(AnimationClip[] clips) { }

	public void AddRange(IList<ITransition> transitions) { }

	public void AddRange(ITransition[] clips) { }

	public void AddRange(IList<Object> children) { }

	public void AddRange(Object[] clips) { }

	private override void Animancer.ICopyable<Animancer.ManualMixerState>.CopyFrom(ManualMixerState copyFrom) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	protected void ApplySynchronizeChildren(ref bool needsMoreUpdates) { }

	public float CalculateRealEffectiveSpeed() { }

	public static float CalculateTotalWeight(AnimancerState[] states, int count) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public AnimationScriptPlayable CreatePlayable(AnimancerPlayable root, T job, bool processInputs = false) { }

	protected virtual void CreatePlayable(out Playable playable) { }

	protected void CreatePlayable(out Playable playable, T job, bool processInputs = false) { }

	public virtual void Destroy() { }

	public void DestroyChildren() { }

	protected void DisableRemainingStates(int previousIndex) { }

	public void DontSynchronize(AnimancerState state) { }

	public void DontSynchronizeChildren() { }

	public void EnsureRemainingChildCapacity(int minimumCapacity) { }

	protected override void ForceRecalculateWeights() { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual bool get_ApplyAnimatorIK() { }

	public virtual bool get_ApplyFootIK() { }

	public virtual Vector3 get_AverageVelocity() { }

	public int get_ChildCapacity() { }

	public virtual int get_ChildCount() { }

	[CompilerGenerated]
	protected AnimancerState[] get_ChildStates() { }

	public virtual AnimationClip get_Clip() { }

	[CompilerGenerated]
	public static int get_DefaultChildCapacity() { }

	public virtual bool get_IsLooping() { }

	public virtual bool get_KeepChildrenConnected() { }

	public virtual float get_Length() { }

	[CompilerGenerated]
	public static float get_MinimumSynchronizeChildrenWeight() { }

	protected override int get_ParameterCount() { }

	public virtual double get_RawTime() { }

	public int get_SynchronizedChildCount() { }

	public AnimancerState[] get_SynchronizedChildren() { }

	[CompilerGenerated]
	public static bool get_SynchronizeNewChildren() { }

	[CompilerGenerated]
	public bool get_WeightsAreDirty() { }

	public virtual AnimancerState GetChild(int index) { }

	public override string GetDisplayKey(AnimancerState state) { }

	public virtual FastEnumerator<AnimancerState> GetEnumerator() { }

	public T GetJobData() { }

	protected override string GetParameterName(int index) { }

	protected override AnimatorControllerParameterType GetParameterType(int index) { }

	protected override object GetParameterValue(int index) { }

	public static ManualMixerState GetParentMixer(IPlayableWrapper node) { }

	public ManualMixerState GetParentMixer() { }

	private bool GetSynchronizedTimeDetails(out float totalWeight, out float normalizedTime, out float length) { }

	private void GetTimeDetails(out float totalWeight, out float normalizedTime, out float length) { }

	public int IndexOf(AnimancerState child) { }

	public void InitializeSynchronizedChildren(Boolean[] synchronizeChildren) { }

	public static bool IsChildOf(IPlayableWrapper child, IPlayableWrapper parent) { }

	public bool IsSynchronized(AnimancerState state) { }

	public virtual void MoveTime(double time, bool normalized) { }

	public void NormalizeDurations() { }

	public void NormalizeWeights(float totalWeight) { }

	protected private virtual void OnAddChild(AnimancerState state) { }

	protected override void OnChildCapacityChanged() { }

	protected private virtual void OnRemoveChild(AnimancerState state) { }

	protected virtual void OnSetIsPlaying() { }

	public bool RecalculateWeights() { }

	public void Remove(AnimancerState child, bool destroy) { }

	public void Remove(int index, bool destroy) { }

	public ClipState Set(int index, AnimationClip clip, bool destroyPrevious) { }

	public void Set(int index, AnimancerState child, bool destroyPrevious) { }

	public AnimancerState Set(int index, object child, bool destroyPrevious) { }

	public AnimancerState Set(int index, ITransition transition, bool destroyPrevious) { }

	public virtual void set_ApplyAnimatorIK(bool value) { }

	public virtual void set_ApplyFootIK(bool value) { }

	public void set_ChildCapacity(int value) { }

	[CompilerGenerated]
	private void set_ChildStates(AnimancerState[] value) { }

	[CompilerGenerated]
	public static void set_DefaultChildCapacity(int value) { }

	[CompilerGenerated]
	public static void set_MinimumSynchronizeChildrenWeight(float value) { }

	public virtual void set_RawTime(double value) { }

	public void set_SynchronizedChildren(AnimancerState[] value) { }

	[CompilerGenerated]
	public static void set_SynchronizeNewChildren(bool value) { }

	[CompilerGenerated]
	public void set_WeightsAreDirty(bool value) { }

	public void SetChildrenTime(float value, bool normalized = false) { }

	public void SetJobData(T value) { }

	protected override void SetParameterValue(int index, object value) { }

	public void Synchronize(AnimancerState state) { }

	private void SynchronizeDirect(AnimancerState state) { }

	public virtual string ToString() { }

	protected private virtual void Update(out bool needsMoreUpdates) { }

}

