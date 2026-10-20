namespace Uncapped;

public interface IUITween
{

	public int ActivePriority
	{
		 get { } //Length: 0
	}

	public bool CanInterrupt
	{
		 get { } //Length: 0
	}

	public bool HoldAtEnd
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int InterruptPriority
	{
		 get { } //Length: 0
	}

	public Tween DoTween() { }

	public int get_ActivePriority() { }

	public bool get_CanInterrupt() { }

	public bool get_HoldAtEnd() { }

	public int get_InterruptPriority() { }

	public void Restore() { }

	public void set_HoldAtEnd(bool value) { }

}

