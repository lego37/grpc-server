namespace Uncapped;

public class AttackAbilityConfig : AbilityConfig, ITargetAbility
{

	public override bool ExcludesSelf
	{
		 get { } //Length: 3
	}

	public AttackAbilityConfig(UnitLabelCache unitLabelCache) { }

	public override bool get_ExcludesSelf() { }

}

