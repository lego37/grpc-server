namespace Doozy.Runtime.Reactor.Easings;

public class Easer
{
	[CompilerGenerated]
	private EaseMode <easeMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IEasing <easing>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AnimationCurve <animationCurve>k__BackingField; //Field offset: 0x20

	public private AnimationCurve animationCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private EaseMode easeMode
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public private IEasing easing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Easer() { }

	public float Evaluate(float time) { }

	[CompilerGenerated]
	public AnimationCurve get_animationCurve() { }

	[CompilerGenerated]
	public EaseMode get_easeMode() { }

	[CompilerGenerated]
	public IEasing get_easing() { }

	[CompilerGenerated]
	private void set_animationCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_easeMode(EaseMode value) { }

	[CompilerGenerated]
	private void set_easing(IEasing value) { }

	public void SetAnimationCurve(AnimationCurve curve) { }

	public void SetEase(Ease ease) { }

}

