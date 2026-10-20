namespace Uncapped;

public class BuildExpansionAbilityConfig : AbilityConfig
{

	public BuildExpansionAbilityConfig(UnitLabelCache unitLabelCache) { }

	public virtual bool CanCast(IReadOnlySimFrameComponentBuffers buffers, uint entityId, uint armyId) { }

}

