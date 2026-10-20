namespace Uncapped;

public interface IVariableLoader
{

	public int Priority
	{
		 get { } //Length: 0
	}

	public int get_Priority() { }

	public void Load(VariableRegister varReg) { }

}

