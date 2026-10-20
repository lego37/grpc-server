namespace Uncapped.UI;

public class SingleUnitDamageModifierTextDisplay : IDamageModifierTextDisplay
{
	[SerializeField]
	private IntKey<UnitType> _unit; //Field offset: 0x10

	private override string Uncapped.UI.IDamageModifierTextDisplay.TargetRequirementText
	{
		private get { } //Length: 149
	}

	public SingleUnitDamageModifierTextDisplay() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.get_TargetRequirementText() { }

	private override string Uncapped.UI.IDamageModifierTextDisplay.GetTooltipText(StaticGameData staticGameData, DamageModifierDisplayConfig displayConfig, IntKey<EntityLabel> entityLabel) { }

}

