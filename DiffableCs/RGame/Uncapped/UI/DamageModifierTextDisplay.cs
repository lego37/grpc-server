namespace Uncapped.UI;

public class DamageModifierTextDisplay : IDamageModifierTextDisplay
{
	[SerializeField]
	private LocalizedString _targetRequirementText; //Field offset: 0x10
	[SerializeField]
	private LocalizedString _tooltipText; //Field offset: 0x18

	private override string Uncapped.UI.IDamageModifierTextDisplay.TargetRequirementText
	{
		private get { } //Length: 29
	}

	public DamageModifierTextDisplay() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.get_TargetRequirementText() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.GetTooltipText(StaticGameData staticGameData, DamageModifierDisplayConfig displayConfig, IntKey<EntityLabel> entityLabel) { }

}

