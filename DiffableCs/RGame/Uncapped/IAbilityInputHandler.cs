namespace Uncapped;

public interface IAbilityInputHandler
{

	public void OnAbilityRepeatCastChange(AbilityButton button, ButtonActivationInfo buttonActivatedInfo) { }

	public void OnActivateAbilityInputAction(AbilityButton button, ButtonActivationInfo buttonActivatedInfo) { }

}

