namespace Doozy.Runtime.Mody;

public interface IHaveActions
{

	public void ActivateActions() { }

	public bool ContainsAction(string actionName) { }

	public void DeactivateActions() { }

	public void Execute(string actionName, RunAction method, bool ignoreCooldown = false, bool forced = false) { }

	public void FinishAction(string actionName) { }

	public void FinishAllActions() { }

	public ModyAction GetAction(string actionName) { }

	public void StartAction(string actionName, bool ignoreCooldown, bool forced = false) { }

	public void StopAction(string actionName) { }

	public void StopAllActions() { }

}

