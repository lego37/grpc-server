namespace Uncapped;

public class MoveAbilityConfig : AbilityConfig, ITargetAbility
{

	public override bool ExcludesSelf
	{
		 get { } //Length: 3
	}

	public MoveAbilityConfig(UnitLabelCache unitLabelCache) { }

	public override bool get_ExcludesSelf() { }

}

