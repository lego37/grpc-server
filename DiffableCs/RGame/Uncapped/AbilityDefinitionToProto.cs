namespace Uncapped;

public class AbilityDefinitionToProto : BaseToProto<AbilityDefinition, AbilityConfig>
{

	public AbilityDefinitionToProto() { }

	protected virtual AbilityConfig ToProto(AbilityDefinition abilityDef) { }

}

