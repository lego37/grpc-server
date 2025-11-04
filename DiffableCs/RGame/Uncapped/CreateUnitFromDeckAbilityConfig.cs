namespace Uncapped;

public class CreateUnitFromDeckAbilityConfig : AbilityConfig
{
	[CompilerGenerated]
	private int <DeckSlot>k__BackingField; //Field offset: 0x40
	private SimPlayersBuffer _simPlayers; //Field offset: 0x48
	private StaticGameData _staticGameData; //Field offset: 0x50

	public private int DeckSlot
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CreateUnitFromDeckAbilityConfig(UnitLabelCache unitLabelCache, SimPlayersBuffer simPlayers) { }

	public virtual void FromProto(AbilityConfig abilityConfig, StaticGameData staticGameDataConfigs) { }

	[CompilerGenerated]
	public int get_DeckSlot() { }

	public virtual Charges GetCharges(uint armyId) { }

	public virtual Prerequisite GetPrerequisite(uint armyId) { }

	public virtual ResourceCost GetResourceCost(uint armyId) { }

	public virtual float GetSupplyCost(uint armyId) { }

	public EntityConfig ResolveEntityConfigFromArmyDeck(uint armyId) { }

	[CompilerGenerated]
	private void set_DeckSlot(int value) { }

}

