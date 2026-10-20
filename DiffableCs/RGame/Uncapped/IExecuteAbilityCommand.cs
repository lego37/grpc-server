namespace Uncapped;

public interface IExecuteAbilityCommand : ICommand
{

	public IEnumerable<ExecuteCommandEntityTypeData> CastersByType
	{
		 get { } //Length: 0
	}

	public bool Queued
	{
		 get { } //Length: 0
	}

	public IEnumerable<ExecuteCommandEntityTypeData> get_CastersByType() { }

	public bool get_Queued() { }

}

