namespace Animancer;

[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/AnimancerTransitionAssetBase")]
public abstract class AnimancerTransitionAssetBase : ScriptableObject, ITransition, IHasKey, IPolymorphic, IWrapper, IAnimationClipSource
{
	internal class UnShared : UnShared<AnimancerTransitionAssetBase>
	{

		public UnShared() { }

	}

	internal class UnShared : ITransition, IHasKey, IPolymorphic, ITransitionWithEvents, IHasEvents, IWrapper
	{
		[SerializeField]
		private TAsset _Asset; //Field offset: 0x0
		private AnimancerState _BaseState; //Field offset: 0x0
		private Sequence _Events; //Field offset: 0x0

		private override object Animancer.IWrapper.WrappedObject
		{
			private get { } //Length: 5
		}

		public TAsset Asset
		{
			 get { } //Length: 5
			 set { } //Length: 212
		}

		public AnimancerState BaseState
		{
			 get { } //Length: 5
			 set { } //Length: 101
		}

		public ITransition BaseTransition
		{
			 get { } //Length: 42
		}

		public override Sequence Events
		{
			 get { } //Length: 244
		}

		public override float FadeDuration
		{
			 get { } //Length: 42
		}

		public override FadeMode FadeMode
		{
			 get { } //Length: 42
		}

		public bool HasAsset
		{
			 get { } //Length: 202
		}

		public override bool IsValid
		{
			 get { } //Length: 149
		}

		public override object Key
		{
			 get { } //Length: 42
		}

		public override Serializable SerializedEvents
		{
			 get { } //Length: 197
		}

		public UnShared`1() { }

		private override AnimancerState Animancer.ITransition.CreateState() { }

		private override object Animancer.IWrapper.get_WrappedObject() { }

		public override void Apply(AnimancerState state) { }

		[Conditional("UNITY_ASSERTIONS")]
		private void AssertAsset() { }

		public void ClearCachedEvents() { }

		public TAsset get_Asset() { }

		public AnimancerState get_BaseState() { }

		public ITransition get_BaseTransition() { }

		public override Sequence get_Events() { }

		public override float get_FadeDuration() { }

		public override FadeMode get_FadeMode() { }

		public bool get_HasAsset() { }

		public override bool get_IsValid() { }

		public override object get_Key() { }

		public override Serializable get_SerializedEvents() { }

		protected override void OnSetBaseState() { }

		public void set_Asset(TAsset value) { }

		protected void set_BaseState(AnimancerState value) { }

	}

	internal class UnShared : UnShared<TAsset>, ITransition<TState>, ITransition, IHasKey, IPolymorphic
	{
		private TState _State; //Field offset: 0x0

		public virtual Serializable SerializedEvents
		{
			 get { } //Length: 87
		}

		public override TState State
		{
			 get { } //Length: 288
			 set { } //Length: 92
		}

		public TTransition Transition
		{
			 get { } //Length: 32
			 set { } //Length: 107
		}

		public UnShared`3() { }

		public override TState CreateState() { }

		public virtual Serializable get_SerializedEvents() { }

		public override TState get_State() { }

		public TTransition get_Transition() { }

		protected virtual void OnSetBaseState() { }

		protected void set_State(TState value) { }

		public void set_Transition(TTransition value) { }

	}


	private override object Animancer.IWrapper.WrappedObject
	{
		private get { } //Length: 20
	}

	public override float FadeDuration
	{
		 get { } //Length: 99
	}

	public override FadeMode FadeMode
	{
		 get { } //Length: 99
	}

	public override bool IsValid
	{
		 get { } //Length: 167
	}

	public override object Key
	{
		 get { } //Length: 96
	}

	protected AnimancerTransitionAssetBase() { }

	private override object Animancer.IWrapper.get_WrappedObject() { }

	public override void Apply(AnimancerState state) { }

	public override AnimancerState CreateState() { }

	public override float get_FadeDuration() { }

	public override FadeMode get_FadeMode() { }

	public override bool get_IsValid() { }

	public override object get_Key() { }

	public override void GetAnimationClips(List<AnimationClip> clips) { }

	public abstract ITransition GetTransition() { }

}

