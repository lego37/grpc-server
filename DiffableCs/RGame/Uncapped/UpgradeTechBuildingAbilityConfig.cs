namespace Uncapped;

public class UpgradeTechBuildingAbilityConfig : AbilityConfig
{
	public TechBuilding TechBuilding; //Field offset: 0x40
	public TechTier TechTier; //Field offset: 0x44
	public float ResearchTime; //Field offset: 0x48
	private SimPlayersBuffer _simPlayers; //Field offset: 0x50
	private StaticGameData _staticGameData; //Field offset: 0x58

	public UpgradeTechBuildingAbilityConfig(UnitLabelCache unitLabelCache, SimPlayersBuffer simPlayers) { }

	public virtual bool CanCast(IReadOnlySimFrameComponentBuffers buffers, uint entityId, uint armyId) { }

	public virtual void FromProto(AbilityConfig abilityConfig, StaticGameData staticGameDataConfigs) { }

	public bool IsFullyCompleted(TechInfo techInfo, uint armyId) { }

}

