namespace Uncapped;

public class DeckPanelContainer
{
	public BuildPanel BuildingGrid; //Field offset: 0x10
	public UnitAbilityPanel UnitGrid; //Field offset: 0x18
	public ClientGlobalConfigDefinition ClientGlobalConfig; //Field offset: 0x20
	private Dictionary<ValueTuple`2<TechBuilding, TechTier>, List`1<ICreateUnitDeckAbility>> _unitUnlocks; //Field offset: 0x28
	private Dictionary<ValueTuple`2<TechBuilding, TechTier>, AbilityGroup> _techAbilities; //Field offset: 0x30
	private Dictionary<AbilityGroup, List`1<ICreateUnitDeckAbility>> _abilityCasters; //Field offset: 0x38
	private UnitManager _unitManager; //Field offset: 0x40
	private StaticGameData _staticGameData; //Field offset: 0x48

	public DeckPanelContainer() { }

	private void BuildData() { }

	private void CacheAbilityCasters(List<ICreateUnitDeckAbility> allCreateAbilities, AbilityGroup abilityGroup) { }

	private void CacheUpgradeTechAbilityGroup(AbilityGroup abilityGroup) { }

	public void InjectGameDependencies(IGameDependenciesProvider gameDeps) { }

	public bool TryGetAbilityCasters(AbilityGroup abilityGroup, out List<ICreateUnitDeckAbility>& abilityCasters) { }

	public bool TryGetTechAbility(TechBuilding techBuilding, TechTier techTier, out AbilityGroup abilityGroup) { }

	public bool TryGetUnitUnlocks(TechBuilding techBuilding, TechTier techTier, out List<ICreateUnitDeckAbility>& unitUnlocks) { }

	public void UpdateDeck(Deck deck) { }

	public void UpdateDeck(SimDeck deck) { }

}

