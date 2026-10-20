namespace Uncapped;

public interface IMenuUIStateCondition
{

	public void EvaluateNextTriggerState(ref MenuUIState state) { }

	public void UpdateCurrentTriggerState(ref MenuUIState state) { }

}

