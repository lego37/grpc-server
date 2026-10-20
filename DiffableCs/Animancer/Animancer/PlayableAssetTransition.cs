namespace Animancer;

public class PlayableAssetTransition : AnimancerTransition<PlayableAssetState>, ITransition, ITransition<PlayableAssetState>, ITransition, IHasKey, IPolymorphic, IAnimationClipCollection, ICopyable<PlayableAssetTransition>
{
	[SerializeField]
	[Tooltip("The asset to play")]
	private PlayableAsset _Asset; //Field offset: 0x38
	[SerializeField]
	[Tooltip("How fast the animation will play, e.g:\n• 0x = paused\n• 1x = normal speed\n• -2x = double speed backwards\n• Disabled = keep previous speed\n• Middle Click = reset to default value")]
	private float _Speed; //Field offset: 0x40
	[SerializeField]
	[Tooltip("• Enabled = use FadeMode.FromStart and always restart at this time.\n• Disabled = use FadeMode.FixedSpeed and continue from the current time if already playing.\n• x = Normalized, s = Seconds, f = Frame")]
	private float _NormalizedStartTime; //Field offset: 0x44
	[NonReorderable]
	[SerializeField]
	[Tooltip("The objects controlled by each of the tracks in the Asset")]
	private Object[] _Bindings; //Field offset: 0x48

	public PlayableAsset Asset
	{
		 get { } //Length: 5
	}

	public Object[] Bindings
	{
		 get { } //Length: 5
	}

	public virtual bool IsValid
	{
		 get { } //Length: 202
	}

	public virtual object Key
	{
		 get { } //Length: 5
	}

	public virtual object MainObject
	{
		 get { } //Length: 5
	}

	public virtual float MaximumDuration
	{
		 get { } //Length: 253
	}

	public virtual float NormalizedStartTime
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public virtual float Speed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public PlayableAssetTransition() { }

	private override void Animancer.IAnimationClipCollection.GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(PlayableAssetTransition copyFrom) { }

	public virtual PlayableAssetState CreateState() { }

	public PlayableAsset get_Asset() { }

	public Object[] get_Bindings() { }

	public virtual bool get_IsValid() { }

	public virtual object get_Key() { }

	public virtual object get_MainObject() { }

	public virtual float get_MaximumDuration() { }

	public virtual float get_NormalizedStartTime() { }

	public virtual float get_Speed() { }

	public virtual void set_NormalizedStartTime(float value) { }

	public virtual void set_Speed(float value) { }

}

