namespace Uncapped;

public interface IController
{

	public T Context
	{
		 get { } //Length: 0
	}

	public void GainControl() { }

	public T get_Context() { }

	public void LoseControl() { }

}

