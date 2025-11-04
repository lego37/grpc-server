namespace Uncapped;

public abstract class UITween : IUITween, IAwakeMonoEventProvider
{
	[SerializeField]
	[Tooltip("Higher number can interrupt lower active priority tween")]
	private int _interruptPriority; //Field offset: 0x10
	[SerializeField]
	private int _activePriority; //Field offset: 0x14
	[SerializeField]
	private bool _holdAtEnd; //Field offset: 0x18

	public override bool CanInterrupt
	{
		 get { } //Length: 8
	}

	public override bool HoldAtEnd
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private override int Uncapped.IUITween.ActivePriority
	{
		private get { } //Length: 4
	}

	private override int Uncapped.IUITween.InterruptPriority
	{
		private get { } //Length: 112
	}

	protected UITween() { }

	public abstract Tween DoTween() { }

	public override bool get_CanInterrupt() { }

	public override bool get_HoldAtEnd() { }

	public abstract void InitEvent() { }

	public abstract void Restore() { }

	public override void set_HoldAtEnd(bool value) { }

	private override int Uncapped.IUITween.get_ActivePriority() { }

	private override int Uncapped.IUITween.get_InterruptPriority() { }

}

