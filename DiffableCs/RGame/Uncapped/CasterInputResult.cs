namespace Uncapped;

public struct CasterInputResult
{
	public ICommand Command; //Field offset: 0x0
	public bool ContinueCasting; //Field offset: 0x8
	public AbilityGroup AbilityGroup; //Field offset: 0x10
	public bool IsHoveringOverUnit; //Field offset: 0x18

	public CasterInputResult(ICommand command, AbilityGroup abilityGroup, bool continueCasting = false, bool isHoveringOverUnit = false) { }

}

