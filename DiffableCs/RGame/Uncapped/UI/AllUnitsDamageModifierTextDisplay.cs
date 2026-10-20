namespace Uncapped.UI;

public class AllUnitsDamageModifierTextDisplay : IDamageModifierTextDisplay
{
	[SerializeField]
	private LocalizedString _targetRequirementText; //Field offset: 0x10

	private override string Uncapped.UI.IDamageModifierTextDisplay.TargetRequirementText
	{
		private get { } //Length: 29
	}

	public AllUnitsDamageModifierTextDisplay() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.get_TargetRequirementText() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.GetTooltipText(StaticGameData staticGameData, DamageModifierDisplayConfig displayConfig, IntKey<EntityLabel> entityLabel) { }

}

