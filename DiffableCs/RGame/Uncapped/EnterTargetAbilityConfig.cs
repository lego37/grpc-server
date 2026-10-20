namespace Uncapped;

public class EnterTargetAbilityConfig : AbilityConfig, ITargetAbility
{

	public override bool ExcludesSelf
	{
		 get { } //Length: 3
	}

	public EnterTargetAbilityConfig(UnitLabelCache unitLabelCache) { }

	public override bool get_ExcludesSelf() { }

}

