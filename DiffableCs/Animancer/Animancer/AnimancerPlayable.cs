namespace Animancer;

public class AnimancerPlayable : PlayableBehaviour, IEnumerator, IPlayableWrapper, IAnimationClipCollection
{
	[DefaultMember("Item")]
	internal class LayerList : IEnumerable<AnimancerLayer>, IEnumerable, IAnimationClipCollection
	{
		[CompilerGenerated]
		private static int <DefaultCapacity>k__BackingField; //Field offset: 0x0
		protected readonly AnimancerPlayable Root; //Field offset: 0x10
		private AnimancerLayer[] _Layers; //Field offset: 0x18
		protected readonly AnimationLayerMixerPlayable LayerMixer; //Field offset: 0x20
		private int _Count; //Field offset: 0x30

		public Vector3 AverageVelocity
		{
			 get { } //Length: 552
		}

		public int Capacity
		{
			 get { } //Length: 26
			 set { } //Length: 234
		}

		public int Count
		{
			 get { } //Length: 4
			 set { } //Length: 614
		}

		public static int DefaultCapacity
		{
			[CompilerGenerated]
			 get { } //Length: 82
			[CompilerGenerated]
			 set { } //Length: 87
		}

		public AnimancerLayer Item
		{
			 get { } //Length: 73
		}

		private static LayerList() { }

		protected LayerList(AnimancerPlayable root) { }

		internal LayerList(AnimancerPlayable root, out Playable layerMixer) { }

		protected void Activate(AnimancerPlayable root, Playable mixer) { }

		public override void Activate(AnimancerPlayable root) { }

		public AnimancerLayer Add() { }

		public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

		public Vector3 get_AverageVelocity() { }

		public int get_Capacity() { }

		public int get_Count() { }

		[CompilerGenerated]
		public static int get_DefaultCapacity() { }

		public AnimancerLayer get_Item(int index) { }

		public FastEnumerator<AnimancerLayer> GetEnumerator() { }

		public AnimancerLayer GetLayer(int index) { }

		public override bool IsAdditive(int index) { }

		public void set_Capacity(int value) { }

		public void set_Count(int value) { }

		[CompilerGenerated]
		public static void set_DefaultCapacity(int value) { }

		public override void SetAdditive(int index, bool value) { }

		[Conditional("UNITY_EDITOR")]
		public void SetDebugName(int index, string name) { }

		public override void SetMask(int index, AvatarMask mask) { }

		public void SetMinCount(int min) { }

		public static void SetMinDefaultCapacity(int min) { }

		private override IEnumerator<AnimancerLayer> System.Collections.Generic.IEnumerable<Animancer.AnimancerLayer>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private class PostUpdate : PlayableBehaviour
	{
		private static readonly PostUpdate Template; //Field offset: 0x0
		private AnimancerPlayable _Root; //Field offset: 0x10
		private Playable _Playable; //Field offset: 0x18
		private bool _IsConnected; //Field offset: 0x28

		public bool IsConnected
		{
			 get { } //Length: 5
			 set { } //Length: 236
		}

		private static PostUpdate() { }

		public PostUpdate() { }

		public static PostUpdate Create(AnimancerPlayable root) { }

		public bool get_IsConnected() { }

		public virtual void OnPlayableCreate(Playable playable) { }

		public virtual void PrepareFrame(Playable playable, FrameData info) { }

		public void set_IsConnected(bool value) { }

	}

	[DefaultMember("Item")]
	internal class StateDictionary : IEnumerable<AnimancerState>, IEnumerable, IAnimationClipCollection
	{
		[CompilerGenerated]
		private static IEqualityComparer<Object> <EqualityComparer>k__BackingField; //Field offset: 0x0
		private readonly AnimancerPlayable Root; //Field offset: 0x10
		private readonly Dictionary<Object, AnimancerState> States; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 68
		}

		public AnimancerState Current
		{
			 get { } //Length: 90
		}

		public static IEqualityComparer<Object> EqualityComparer
		{
			[CompilerGenerated]
			 get { } //Length: 83
			[CompilerGenerated]
			 set { } //Length: 167
		}

		public AnimancerState Item
		{
			 get { } //Length: 121
		}

		public AnimancerState Item
		{
			 get { } //Length: 130
		}

		public AnimancerState Item
		{
			 get { } //Length: 88
		}

		private static StateDictionary() { }

		internal StateDictionary(AnimancerPlayable root) { }

		public ClipState Create(AnimationClip clip) { }

		public ClipState Create(object key, AnimationClip clip) { }

		public void CreateIfNew(AnimationClip[] clips) { }

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2) { }

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1, AnimationClip clip2, AnimationClip clip3) { }

		public void CreateIfNew(AnimationClip clip0, AnimationClip clip1) { }

		public bool Destroy(object key) { }

		public bool Destroy(IHasKey hasKey) { }

		public bool Destroy(AnimationClip clip) { }

		public void DestroyAll(IAnimationClipSource source) { }

		public void DestroyAll(IEnumerable<AnimationClip> clips) { }

		public void DestroyAll(IList<AnimationClip> clips) { }

		public void DestroyAll(IAnimationClipCollection source) { }

		public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

		public int get_Count() { }

		public AnimancerState get_Current() { }

		[CompilerGenerated]
		public static IEqualityComparer<Object> get_EqualityComparer() { }

		public AnimancerState get_Item(object key) { }

		public AnimancerState get_Item(IHasKey hasKey) { }

		public AnimancerState get_Item(AnimationClip clip) { }

		public static string GetClipMismatchError(object key, AnimationClip oldClip, AnimationClip newClip) { }

		public Enumerator<Object, AnimancerState> GetEnumerator() { }

		public AnimancerState GetOrCreate(object key, AnimationClip clip, bool allowSetClip = false) { }

		public AnimancerState GetOrCreate(ITransition transition) { }

		public AnimancerState GetOrCreate(AnimationClip clip, bool allowSetClip = false) { }

		internal void Register(AnimancerState state) { }

		[CompilerGenerated]
		public static void set_EqualityComparer(IEqualityComparer<Object> value) { }

		private override IEnumerator<AnimancerState> System.Collections.Generic.IEnumerable<Animancer.AnimancerState>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public bool TryGet(object key, out AnimancerState state) { }

		public bool TryGet(IHasKey hasKey, out AnimancerState state) { }

		public bool TryGet(AnimationClip clip, out AnimancerState state) { }

		internal void Unregister(AnimancerState state) { }

	}

	private static float _DefaultFadeDuration; //Field offset: 0x0
	private static readonly AnimancerPlayable Template; //Field offset: 0x8
	[CompilerGenerated]
	private static AnimancerPlayable <Current>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static float <DeltaTime>k__BackingField; //Field offset: 0x18
	private static KeyedList<IUpdatable> _CurrentUpdatables; //Field offset: 0x20
	private static int _CurrentUpdatable; //Field offset: 0x28
	internal PlayableGraph _Graph; //Field offset: 0x10
	internal Playable _RootPlayable; //Field offset: 0x20
	internal Playable _LayerMixer; //Field offset: 0x30
	[CompilerGenerated]
	private LayerList <Layers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private StateDictionary <States>k__BackingField; //Field offset: 0x48
	private KeyedList<IUpdatable> _PreUpdatables; //Field offset: 0x50
	private KeyedList<IUpdatable> _PostUpdatables; //Field offset: 0x58
	private PostUpdate _PostUpdate; //Field offset: 0x60
	[CompilerGenerated]
	private IAnimancerComponent <Component>k__BackingField; //Field offset: 0x68
	private float _Speed; //Field offset: 0x70
	private bool _KeepChildrenConnected; //Field offset: 0x74
	private bool _SkipFirstFade; //Field offset: 0x75
	private List<IDisposable> _Disposables; //Field offset: 0x78
	private bool _ApplyAnimatorIK; //Field offset: 0x80
	private bool _ApplyFootIK; //Field offset: 0x81
	private bool _IsGraphPlaying; //Field offset: 0x82
	[CompilerGenerated]
	private ulong <FrameID>k__BackingField; //Field offset: 0x88

	private override int Animancer.IPlayableWrapper.ChildCount
	{
		private get { } //Length: 26
	}

	private override IPlayableWrapper Animancer.IPlayableWrapper.Parent
	{
		private get { } //Length: 3
	}

	private override Playable Animancer.IPlayableWrapper.Playable
	{
		private get { } //Length: 11
	}

	private override float Animancer.IPlayableWrapper.Weight
	{
		private get { } //Length: 9
	}

	public override bool ApplyAnimatorIK
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public override bool ApplyFootIK
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public int CommandCount
	{
		 get { } //Length: 80
	}

	public private IAnimancerComponent Component
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private static AnimancerPlayable Current
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 183
	}

	public static float DefaultFadeDuration
	{
		 get { } //Length: 84
		 set { } //Length: 97
	}

	public private static float DeltaTime
	{
		[CompilerGenerated]
		 get { } //Length: 85
		[CompilerGenerated]
		private set { } //Length: 98
	}

	public List<IDisposable> Disposables
	{
		 get { } //Length: 191
	}

	public private ulong FrameID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PlayableGraph Graph
	{
		 get { } //Length: 11
	}

	public bool IsGraphPlaying
	{
		 get { } //Length: 8
		 set { } //Length: 18
	}

	public bool IsValid
	{
		 get { } //Length: 79
	}

	public override bool KeepChildrenConnected
	{
		 get { } //Length: 5
		 set { } //Length: 369
	}

	public private LayerList Layers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public int PostUpdatableCount
	{
		 get { } //Length: 74
	}

	public int PreUpdatableCount
	{
		 get { } //Length: 74
	}

	public bool SkipFirstFade
	{
		 get { } //Length: 5
		 set { } //Length: 132
	}

	public override float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 99
	}

	public private StateDictionary States
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 3
	}

	public DirectorUpdateMode UpdateMode
	{
		 get { } //Length: 79
		 set { } //Length: 92
	}

	private static AnimancerPlayable() { }

	public AnimancerPlayable() { }

	private override int Animancer.IPlayableWrapper.get_ChildCount() { }

	private override IPlayableWrapper Animancer.IPlayableWrapper.get_Parent() { }

	private override Playable Animancer.IPlayableWrapper.get_Playable() { }

	private override float Animancer.IPlayableWrapper.get_Weight() { }

	private override AnimancerNode Animancer.IPlayableWrapper.GetChild(int index) { }

	private static void AppendAll(StringBuilder text, string sectionPrefix, string itemPrefix, ICollection collection, string name) { }

	public void AppendDescription(StringBuilder text) { }

	public void AppendInternalDetails(StringBuilder text, string sectionPrefix, string itemPrefix) { }

	public void CancelPostUpdate(IUpdatable updatable) { }

	public void CancelPreUpdate(IUpdatable updatable) { }

	private void CancelUpdate(KeyedList<IUpdatable> updatables, IUpdatable updatable) { }

	protected static T Create(PlayableGraph graph, T template) { }

	public static AnimancerPlayable Create(PlayableGraph graph) { }

	public static AnimancerPlayable Create() { }

	public void CreateOutput(IAnimancerComponent animancer) { }

	public void CreateOutput(Animator animator, IAnimancerComponent animancer) { }

	public void DestroyGraph() { }

	public bool DestroyOutput() { }

	private void DisposeAll() { }

	public void Evaluate(float deltaTime) { }

	public void Evaluate() { }

	protected virtual void Finalize() { }

	public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public override bool get_ApplyAnimatorIK() { }

	public override bool get_ApplyFootIK() { }

	public int get_CommandCount() { }

	[CompilerGenerated]
	public IAnimancerComponent get_Component() { }

	[CompilerGenerated]
	public static AnimancerPlayable get_Current() { }

	public static float get_DefaultFadeDuration() { }

	[CompilerGenerated]
	public static float get_DeltaTime() { }

	public List<IDisposable> get_Disposables() { }

	[CompilerGenerated]
	public ulong get_FrameID() { }

	public PlayableGraph get_Graph() { }

	public bool get_IsGraphPlaying() { }

	public bool get_IsValid() { }

	public override bool get_KeepChildrenConnected() { }

	[CompilerGenerated]
	public LayerList get_Layers() { }

	public int get_PostUpdatableCount() { }

	public int get_PreUpdatableCount() { }

	public bool get_SkipFirstFade() { }

	public override float get_Speed() { }

	[CompilerGenerated]
	public StateDictionary get_States() { }

	public DirectorUpdateMode get_UpdateMode() { }

	public string GetDescription() { }

	public object GetKey(AnimationClip clip) { }

	private AnimancerLayer GetLocalLayer(AnimancerState state) { }

	public IUpdatable GetPostUpdatable(int index) { }

	public IUpdatable GetPreUpdatable(int index) { }

	public float GetTotalWeight() { }

	public AnimationScriptPlayable InsertOutputJob(T data) { }

	public void InsertOutputPlayable(Playable playable) { }

	public bool IsPlaying() { }

	public bool IsPlaying(IHasKey hasKey) { }

	public bool IsPlaying(object key) { }

	public bool IsPlayingClip(AnimationClip clip) { }

	public static bool IsRunningPostUpdate(AnimancerPlayable animancer) { }

	public virtual void OnPlayableCreate(Playable playable) { }

	public virtual void OnPlayableDestroy(Playable playable) { }

	public void PauseGraph() { }

	public AnimancerState Play(AnimationClip clip, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(AnimationClip clip) { }

	public AnimancerState Play(AnimancerState state) { }

	public AnimancerState Play(AnimancerState state, float fadeDuration, FadeMode mode = 0) { }

	public AnimancerState Play(ITransition transition) { }

	public AnimancerState Play(ITransition transition, float fadeDuration, FadeMode mode = 0) { }

	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	public void RequirePostUpdate(IUpdatable updatable) { }

	public void RequirePreUpdate(IUpdatable updatable) { }

	public override void set_ApplyAnimatorIK(bool value) { }

	public override void set_ApplyFootIK(bool value) { }

	[CompilerGenerated]
	private void set_Component(IAnimancerComponent value) { }

	[CompilerGenerated]
	private static void set_Current(AnimancerPlayable value) { }

	public static void set_DefaultFadeDuration(float value) { }

	[CompilerGenerated]
	private static void set_DeltaTime(float value) { }

	[CompilerGenerated]
	private void set_FrameID(ulong value) { }

	public void set_IsGraphPlaying(bool value) { }

	public void set_KeepChildrenConnected(bool value) { }

	[CompilerGenerated]
	private void set_Layers(LayerList value) { }

	public void set_SkipFirstFade(bool value) { }

	public override void set_Speed(float value) { }

	[CompilerGenerated]
	private void set_States(StateDictionary value) { }

	public void set_UpdateMode(DirectorUpdateMode value) { }

	[Conditional("UNITY_EDITOR")]
	public static void SetNextGraphName(string name) { }

	public AnimancerState Stop(object key) { }

	public AnimancerState Stop(IHasKey hasKey) { }

	public void Stop() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override bool System.Collections.IEnumerator.MoveNext() { }

	private override void System.Collections.IEnumerator.Reset() { }

	public bool TryGetOutput(out PlayableOutput output) { }

	public AnimancerState TryPlay(object key) { }

	public AnimancerState TryPlay(object key, float fadeDuration, FadeMode mode = 0) { }

	public void UnpauseGraph() { }

	private void UpdateAll(KeyedList<IUpdatable> updatables, float deltaTime) { }

}

