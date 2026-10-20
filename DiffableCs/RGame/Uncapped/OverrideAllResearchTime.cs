namespace Uncapped;

public class OverrideAllResearchTime : OverrideToProto<AbilityDefinition, AbilityConfig>
{
	public float ResearchTime; //Field offset: 0x18

	public OverrideAllResearchTime() { }

	protected virtual AbilityConfig ToProto(AbilityDefinition abilityDef) { }

}

