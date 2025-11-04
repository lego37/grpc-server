namespace Doozy.Runtime.Reactor.Reactions;

public class SpriteReaction : DynamicReaction<Sprite, Int32>
{
	public const int DEFAULT_CAPACITY = 100; //Field offset: 0x0
	[CompilerGenerated]
	private List<Sprite> <sprites>k__BackingField; //Field offset: 0x130
	public ReactionCallback<Sprite> OnFrameChangedCallback; //Field offset: 0x138

	public Sprite current
	{
		 get { } //Length: 241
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
		 get { } //Length: 79
	}

	private List<Sprite> sprites
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SpriteReaction() { }

	public SpriteReaction(IEnumerable<Sprite> sprites) { }

	protected virtual void ComputeShake() { }

	protected virtual void ComputeSpring() { }

	public Sprite get_current() { }

	public int get_currentFrame() { }

	public int get_firstFrame() { }

	public int get_lastFrame() { }

	[CompilerGenerated]
	private List<Sprite> get_sprites() { }

	public float GetCurrentFrameProgress() { }

	public int GetFrameAtProgress(float targetProgress) { }

	public float GetProgressAtFrame(int frameNumber) { }

	public virtual float GetProgressAtValue(int value) { }

	public Sprite GetSpriteAtProgress(float targetProgress) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	public virtual void Reset() { }

	public SpriteReaction ReverseSpritesOrder() { }

	[CompilerGenerated]
	private void set_sprites(List<Sprite> value) { }

	public SpriteReaction SetFirstFrame() { }

	public SpriteReaction SetFrame(int frameNumber) { }

	public SpriteReaction SetFrameAtProgress(float targetProgress) { }

	public virtual Reaction SetFrom(int value, bool relative = false) { }

	public SpriteReaction SetLastFrame() { }

	public SpriteReaction SetSprites(List<Sprite> spriteList, bool setFirstFrame = true) { }

	public virtual Reaction SetTo(int value, bool relative = false) { }

	public virtual Reaction SetValue(int value) { }

	public virtual void UpdateCurrentValue() { }

}

