namespace Doozy.Runtime.Reactor.Animations;

public class SpriteAnimation : ReactorAnimation
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Sprite, String> <>9__32_0; //Field offset: 0x8
		public static Func<Sprite, String> <>9__33_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <SortSpritesAz>b__32_0(Sprite item) { }

		internal string <SortSpritesZa>b__33_0(Sprite item) { }

	}

	[CompilerGenerated]
	private ReactorSpriteTarget <spriteTarget>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private List<Sprite> Sprites; //Field offset: 0x48
	[SerializeField]
	private SpriteTargetReaction Animation; //Field offset: 0x50

	public SpriteTargetReaction animation
	{
		 get { } //Length: 186
	}

	public virtual bool hasTarget
	{
		 get { } //Length: 202
	}

	public virtual bool inLoopDelay
	{
		 get { } //Length: 33
	}

	public virtual bool inStartDelay
	{
		 get { } //Length: 33
	}

	public virtual bool isActive
	{
		 get { } //Length: 42
	}

	public virtual bool isEnabled
	{
		 get { } //Length: 33
	}

	public virtual bool isIdle
	{
		 get { } //Length: 33
	}

	public virtual bool isPaused
	{
		 get { } //Length: 33
	}

	public virtual bool isPlaying
	{
		 get { } //Length: 33
	}

	public List<Sprite> sprites
	{
		 get { } //Length: 5
	}

	public private ReactorSpriteTarget spriteTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public int startFrame
	{
		 get { } //Length: 32
		 set { } //Length: 37
	}

	public SpriteAnimation(ReactorSpriteTarget target = null) { }

	public virtual void Finish() { }

	public SpriteTargetReaction get_animation() { }

	public virtual bool get_hasTarget() { }

	public virtual bool get_inLoopDelay() { }

	public virtual bool get_inStartDelay() { }

	public virtual bool get_isActive() { }

	public virtual bool get_isEnabled() { }

	public virtual bool get_isIdle() { }

	public virtual bool get_isPaused() { }

	public virtual bool get_isPlaying() { }

	public List<Sprite> get_sprites() { }

	[CompilerGenerated]
	public ReactorSpriteTarget get_spriteTarget() { }

	public int get_startFrame() { }

	public void Initialize() { }

	public virtual void Pause() { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void PlayFromToProgress(float fromProgress, float toProgress) { }

	public virtual void PlayToProgress(float toProgress) { }

	public virtual void Recycle() { }

	protected virtual void RegisterCallbacks() { }

	public virtual void ResetToStartValues(bool forced = false) { }

	public virtual void Resume() { }

	public virtual void Reverse() { }

	public virtual void Rewind() { }

	[CompilerGenerated]
	private void set_spriteTarget(ReactorSpriteTarget value) { }

	public void set_startFrame(int value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public SpriteAnimation SetSprites(IEnumerable<Sprite> spriteEnumerable) { }

	public void SetTarget(ReactorSpriteTarget target) { }

	public SpriteAnimation SortSpritesAz() { }

	public SpriteAnimation SortSpritesZa() { }

	public virtual void Stop() { }

	public virtual void StopAllReactionsOnTarget() { }

	protected virtual void UnregisterOnFinishCallbacks() { }

	protected virtual void UnregisterOnPlayCallbacks() { }

	protected virtual void UnregisterOnStopCallbacks() { }

	public SpriteAnimation UpdateAnimationSprites() { }

	public virtual void UpdateValues() { }

}

