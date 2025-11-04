namespace Doozy.Runtime.Reactor.Targets;

public abstract class ReactorSpriteTarget : MonoBehaviour
{
	[CompilerGenerated]
	private int <currentFrame>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Sprite <current>k__BackingField; //Field offset: 0x28

	public Sprite current
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int currentFrame
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public abstract bool hasTarget
	{
		 get { } //Length: 0
	}

	public Sprite sprite
	{
		 get { } //Length: 20
		 set { } //Length: 17
	}

	public abstract Type targetType
	{
		 get { } //Length: 0
	}

	protected ReactorSpriteTarget() { }

	public static ReactorSpriteTarget FindTarget(GameObject gameObject) { }

	[CompilerGenerated]
	public Sprite get_current() { }

	[CompilerGenerated]
	public int get_currentFrame() { }

	public abstract bool get_hasTarget() { }

	public Sprite get_sprite() { }

	public abstract Type get_targetType() { }

	public abstract Sprite GetSprite() { }

	[CompilerGenerated]
	public void set_current(Sprite value) { }

	[CompilerGenerated]
	public void set_currentFrame(int value) { }

	public void set_sprite(Sprite value) { }

	public abstract void SetSprite(Sprite value) { }

}

