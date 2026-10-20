namespace Doozy.Runtime.Reactor.Reactions;

public class SpriteTargetReaction : SpriteReaction
{
	[CompilerGenerated]
	private ReactorSpriteTarget <spriteTarget>k__BackingField; //Field offset: 0x140
	[SerializeField]
	private bool Enabled; //Field offset: 0x148
	[SerializeField]
	private int StartFrame; //Field offset: 0x14C
	[SerializeField]
	private FrameReferenceValue FromReferenceValue; //Field offset: 0x150
	[SerializeField]
	private FrameReferenceValue ToReferenceValue; //Field offset: 0x154
	[SerializeField]
	private int FromCustomValue; //Field offset: 0x158
	[SerializeField]
	private int ToCustomValue; //Field offset: 0x15C
	[SerializeField]
	private int FromFrameOffset; //Field offset: 0x160
	[SerializeField]
	private int ToFrameOffset; //Field offset: 0x164
	[SerializeField]
	private float FromCustomProgress; //Field offset: 0x168
	[SerializeField]
	private float ToCustomProgress; //Field offset: 0x16C

	public Sprite currentSprite
	{
		 get { } //Length: 45
		 set { } //Length: 42
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float fromCustomProgress
	{
		 get { } //Length: 9
		 set { } //Length: 39
	}

	public int fromCustomValue
	{
		 get { } //Length: 7
		 set { } //Length: 138
	}

	public int fromFrameOffset
	{
		 get { } //Length: 7
		 set { } //Length: 138
	}

	public FrameReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public private ReactorSpriteTarget spriteTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public int startFrame
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public float toCustomProgress
	{
		 get { } //Length: 9
		 set { } //Length: 39
	}

	public int toCustomValue
	{
		 get { } //Length: 7
		 set { } //Length: 138
	}

	public int toFrameOffset
	{
		 get { } //Length: 7
		 set { } //Length: 138
	}

	public FrameReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public SpriteTargetReaction() { }

	[CompilerGenerated]
	private Sprite <SetTarget>b__48_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__48_1(Sprite value) { }

	public Sprite get_currentSprite() { }

	public bool get_enabled() { }

	public float get_fromCustomProgress() { }

	public int get_fromCustomValue() { }

	public int get_fromFrameOffset() { }

	public FrameReferenceValue get_fromReferenceValue() { }

	[CompilerGenerated]
	public ReactorSpriteTarget get_spriteTarget() { }

	public int get_startFrame() { }

	public float get_toCustomProgress() { }

	public int get_toCustomValue() { }

	public int get_toFrameOffset() { }

	public FrameReferenceValue get_toReferenceValue() { }

	public int GetValue(FrameReferenceValue referenceValue, int refFirstFrame, int refLastFrame, int refCurrentFrame, int refCustomFrame, int refFrameOffset, float refCustomProgress) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	public void set_currentSprite(Sprite value) { }

	public void set_enabled(bool value) { }

	public void set_fromCustomProgress(float value) { }

	public void set_fromCustomValue(int value) { }

	public void set_fromFrameOffset(int value) { }

	public void set_fromReferenceValue(FrameReferenceValue value) { }

	[CompilerGenerated]
	private void set_spriteTarget(ReactorSpriteTarget value) { }

	public void set_startFrame(int value) { }

	public void set_toCustomProgress(float value) { }

	public void set_toCustomValue(int value) { }

	public void set_toFrameOffset(int value) { }

	public void set_toReferenceValue(FrameReferenceValue value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public SpriteTargetReaction SetTarget(ReactorSpriteTarget target) { }

	public void UpdateValues() { }

}

