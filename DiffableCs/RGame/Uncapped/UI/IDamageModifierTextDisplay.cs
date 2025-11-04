namespace Uncapped.UI;

public interface IDamageModifierTextDisplay
{

	public string TargetRequirementText
	{
		 get { } //Length: 0
	}

	public string get_TargetRequirementText() { }

	public string GetTooltipText(StaticGameData staticGameData, DamageModifierDisplayConfig displayConfig, IntKey<EntityLabel> entityLabel) { }

}

