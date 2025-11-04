namespace Doozy.Runtime.Reactor.Reactions;

public class Texture2DReaction : DynamicReaction<Texture2D, Int32>
{
	public const int DEFAULT_CAPACITY = 100; //Field offset: 0x0
	[CompilerGenerated]
	private List<Texture2D> <textures>k__BackingField; //Field offset: 0x130
	public ReactionCallback<Texture2D> OnFrameChangedCallback; //Field offset: 0x138

	public Texture2D current
	{
		 get { } //Length: 231
	}

	public int currentFrame
	{
		 get { } //Length: 7
	}

	public int firstFrame
	{
		 get { } //Length: 3
	}

	public int lastFrame
	{
		 get { } //Length: 91
	}

	public int numberOfFrames
	{
		 get { } //Length: 69
	}

	public private List<Texture2D> textures
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Texture2DReaction() { }

	public Texture2DReaction(IEnumerable<Texture2D> textures) { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public Texture2D get_current() { }

	public int get_currentFrame() { }

	public int get_firstFrame() { }

	public int get_lastFrame() { }

	public int get_numberOfFrames() { }

	[CompilerGenerated]
	public List<Texture2D> get_textures() { }

	public float GetCurrentFrameProgress() { }

	public float GetProgressAtFrame(int frameNumber) { }

	public virtual float GetProgressAtValue(int value) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	public virtual void Reset() { }

	public Texture2DReaction ReverseTexturesOrder() { }

	[CompilerGenerated]
	private void set_textures(List<Texture2D> value) { }

	public Texture2DReaction SetFirstFrame() { }

	public Texture2DReaction SetFrame(int frameNumber) { }

	public Texture2DReaction SetFrameAtProgress(float targetProgress) { }

	public virtual Reaction SetFrom(int value, bool relative = false) { }

	public Texture2DReaction SetLastFrame() { }

	public Texture2DReaction SetTextures(IEnumerable<Texture2D> textures2D) { }

	public virtual Reaction SetTo(int value, bool relative = false) { }

	public virtual Reaction SetValue(int value) { }

	public virtual void UpdateCurrentValue() { }

}

