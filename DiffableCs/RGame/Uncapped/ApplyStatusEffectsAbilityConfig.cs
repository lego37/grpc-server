namespace Uncapped;

public class ApplyStatusEffectsAbilityConfig : AbilityConfig
{
	public List<IntKey`1<StatusEffect>> StatusEffects; //Field offset: 0x40

	public ApplyStatusEffectsAbilityConfig(UnitLabelCache unitLabelCache) { }

	public virtual void FromProto(AbilityConfig abilityConfig, StaticGameData staticGameDataConfigs) { }

}

