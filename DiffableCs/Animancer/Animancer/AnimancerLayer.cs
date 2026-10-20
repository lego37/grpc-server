namespace Animancer;

[DefaultMember("Item")]
public sealed class AnimancerLayer : AnimancerNode, IAnimationClipCollection
{
	[CompilerGenerated]
	private static float <WeightlessThreshold>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static int <MaxCloneCount>k__BackingField; //Field offset: 0x4
	private readonly List<AnimancerState> States; //Field offset: 0x48
	private AnimancerState _CurrentState; //Field offset: 0x50
	[CompilerGenerated]
	private int <CommandCount>k__BackingField; //Field offset: 0x58
	private bool _ApplyAnimatorIK; //Field offset: 0x5C
	private bool _ApplyFootIK; //Field offset: 0x5D

	public virtual bool ApplyAnimatorIK
	{
		 get { } //Length: 5
		 set { } //Length: 11
	}

	public virtual bool ApplyFootIK
	{
		 get { } //Length: 5
		 set { } //Length: 11
	}

	public Vector3 AverageVelocity
	{
		 get { } //Length: 369
	}

	public virtual int ChildCount
	{
		 get { } //Length: 65
	}

	public private int CommandCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnimancerState CurrentState
	{
		 get { } //Length: 5
		private set { } //Length: 90
	}

	public bool IsAdditive
	{
		 get { } //Length: 57
		 set { } //Length: 59
	}

	public AnimancerState Item
	{
		 get { } //Length: 112
	}

	public virtual bool KeepChildrenConnected
	{
		 get { } //Length: 27
	}

	public virtual AnimancerLayer Layer
	{
		 get { } //Length: 4
	}

	public private static int MaxCloneCount
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public virtual IPlayableWrapper Parent
	{
		 get { } //Length: 5
	}

	public static float WeightlessThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		 set { } //Length: 97
	}

	private static AnimancerLayer() { }

	internal AnimancerLayer(AnimancerPlayable root, int index) { }

	public void AddChild(AnimancerState state) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	public void CreateIfNew(AnimationClip[] clips) { }

	public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2, AnimationClip clip3) { }

	public void CreateIfNew(AnimationClip clip0, AnimationClip clip1) { }

	public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2) { }

	protected virtual void CreatePlayable(out Playable playable) { }

	public ClipState CreateState(object key, AnimationClip clip) { }

	public ClipState CreateState(AnimationClip clip) { }

	public void DestroyStates() { }

	private void EvaluateFadeMode(FadeMode mode, ref AnimancerState state, ref float fadeDuration, out float layerFadeDuration) { }

	public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual bool get_ApplyAnimatorIK() { }

	public virtual bool get_ApplyFootIK() { }

	public Vector3 get_AverageVelocity() { }

	public virtual int get_ChildCount() { }

	[CompilerGenerated]
	public int get_CommandCount() { }

	public AnimancerState get_CurrentState() { }

	public bool get_IsAdditive() { }

	public AnimancerState get_Item(int index) { }

	public virtual bool get_KeepChildrenConnected() { }

	public virtual AnimancerLayer get_Layer() { }

	[CompilerGenerated]
	public static int get_MaxCloneCount() { }

	public virtual IPlayableWrapper get_Parent() { }

	[CompilerGenerated]
	public static float get_WeightlessThreshold() { }

	public virtual AnimancerState GetChild(int index) { }

	public virtual FastEnumerator<AnimancerState> GetEnumerator() { }

	public AnimancerState GetOrCreateState(AnimancerState state) { }

	public AnimancerState GetOrCreateState(AnimationClip clip, bool allowSetClip = false) { }

	public AnimancerState GetOrCreateState(ITransition transition) { }

	public AnimancerState GetOrCreateState(object key, AnimationClip clip, bool allowSetClip = false) { }

	public AnimancerState GetOrCreateWeightlessState(AnimancerState state) { }

	public AnimancerState GetState(ref object key) { }

	public float GetTotalWeight() { }

	public bool IsAnyStatePlaying() { }

	public virtual bool IsPlayingAndNotEnding() { }

	public bool IsPlayingClip(AnimationClip clip) { }

	protected private virtual void OnAddChild(AnimancerState state) { }

	protected private virtual void OnRemoveChild(AnimancerState state) { }

	protected private virtual void OnStartFade() { }

	public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimancerState state, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimationClip clip, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimancerState state) { }

	public AnimancerState Play(AnimationClip clip) { }

	public AnimancerState Play(ITransition transition) { }

	public virtual void set_ApplyAnimatorIK(bool value) { }

	public virtual void set_ApplyFootIK(bool value) { }

	[CompilerGenerated]
	private void set_CommandCount(int value) { }

	private void set_CurrentState(AnimancerState value) { }

	public void set_IsAdditive(bool value) { }

	[CompilerGenerated]
	private static void set_MaxCloneCount(int value) { }

	[CompilerGenerated]
	public static void set_WeightlessThreshold(float value) { }

	public void SetMask(AvatarMask mask) { }

	public virtual void Stop() { }

	public virtual string ToString() { }

	public AnimancerState TryPlay(object key, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState TryPlay(object key) { }

}

