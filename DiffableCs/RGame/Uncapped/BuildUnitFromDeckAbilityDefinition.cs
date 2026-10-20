namespace Uncapped;

[CreateAssetMenu(fileName = "BuildUnitFromDeckAbility", menuName = "Scriptable Objects/Abilities/Create Unit From Deck")]
public sealed class BuildUnitFromDeckAbilityDefinition : AbilityDefinition
{
	public const string SpawnLocationTag = "SpawnLocation"; //Field offset: 0x0
	[SerializeField]
	private Slot _deckSlot; //Field offset: 0x48

	public Slot DeckSlot
	{
		 get { } //Length: 4
	}

	public BuildUnitFromDeckAbilityDefinition() { }

	public Slot get_DeckSlot() { }

	private IEnumerable GetDeckSlotType() { }

	public virtual AbilityConfig ToProto() { }

}

