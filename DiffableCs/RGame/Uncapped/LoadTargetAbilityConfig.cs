namespace Uncapped;

public class LoadTargetAbilityConfig : AbilityConfig, ITargetAbility
{

	public override bool ExcludesSelf
	{
		 get { } //Length: 3
	}

	public LoadTargetAbilityConfig(UnitLabelCache unitLabelCache) { }

	public override bool get_ExcludesSelf() { }

}

