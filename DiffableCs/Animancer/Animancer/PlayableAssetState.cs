namespace Animancer;

public class PlayableAssetState : AnimancerState, ICopyable<PlayableAssetState>
{
	internal interface ITransition : ITransition<PlayableAssetState>, ITransition, IHasKey, IPolymorphic
	{

	}

	private PlayableAsset _Asset; //Field offset: 0x80
	private float _Length; //Field offset: 0x88
	private IList<Object> _Bindings; //Field offset: 0x90
	private bool _HasInitializedBindings; //Field offset: 0x98

	public virtual bool ApplyAnimatorIK
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public virtual bool ApplyFootIK
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public PlayableAsset Asset
	{
		 get { } //Length: 8
		 set { } //Length: 84
	}

	public IList<Object> Bindings
	{
		 get { } //Length: 8
		 set { } //Length: 91
	}

	public virtual float Length
	{
		 get { } //Length: 9
	}

	public virtual object MainObject
	{
		 get { } //Length: 8
		 set { } //Length: 256
	}

	public PlayableAssetState(PlayableAsset asset) { }

	private override void Animancer.ICopyable<Animancer.PlayableAssetState>.CopyFrom(PlayableAssetState copyFrom) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	public virtual AnimancerState Clone(AnimancerPlayable root) { }

	public virtual void CopyIKFlags(AnimancerNode copyFrom) { }

	protected virtual void CreatePlayable(out Playable playable) { }

	public virtual void Destroy() { }

	public virtual bool get_ApplyAnimatorIK() { }

	public virtual bool get_ApplyFootIK() { }

	public PlayableAsset get_Asset() { }

	public IList<Object> get_Bindings() { }

	public virtual float get_Length() { }

	public virtual object get_MainObject() { }

	public static void GetBindingDetails(PlayableBinding binding, out string name, out Type type, out bool isMarkers) { }

	private void InitializeBindings() { }

	protected virtual void OnSetIsPlaying() { }

	public virtual void set_ApplyAnimatorIK(bool value) { }

	public virtual void set_ApplyFootIK(bool value) { }

	public void set_Asset(PlayableAsset value) { }

	public void set_Bindings(IList<Object> value) { }

	public virtual void set_MainObject(object value) { }

	public void SetBindings(Object[] bindings) { }

}

