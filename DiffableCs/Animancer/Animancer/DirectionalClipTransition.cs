namespace Animancer;

public class DirectionalClipTransition : ClipTransition, ICopyable<DirectionalClipTransition>
{
	[SerializeField]
	[Tooltip("The animations which used to determine the Clip")]
	private DirectionalAnimationSet _AnimationSet; //Field offset: 0x48

	public DirectionalAnimationSet AnimationSet
	{
		 get { } //Length: 5
	}

	public virtual object MainObject
	{
		 get { } //Length: 5
	}

	public DirectionalClipTransition() { }

	public override void CopyFrom(DirectionalClipTransition copyFrom) { }

	public virtual void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	public DirectionalAnimationSet get_AnimationSet() { }

	public virtual object get_MainObject() { }

	public void SetDirection(Vector2 direction) { }

	public void SetDirection(int direction) { }

	public void SetDirection(Direction direction) { }

	public void SetDirection(Direction direction) { }

}

