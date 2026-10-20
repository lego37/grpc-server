namespace Uncapped.Systems;

public interface IJobUpdate : IGameplaySystem
{

	public int MaxSteps
	{
		 get { } //Length: 0
	}

	public int get_MaxSteps() { }

	public void UpdateSteps(int stepIndex, int lastStep) { }

}

