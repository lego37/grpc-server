namespace Uncapped;

[CreateAssetMenu(fileName = "BuildPanel", menuName = "Scriptable Objects/Command Panels/Build Panel")]
public class BuildPanel : ScriptableObject, IAbilityGrid
{
	internal enum Slot
	{
		Invalid = -1,
		DeckSlot0 = 0,
		DeckSlot1 = 1,
		DeckSlot2 = 2,
		DeckSlot3 = 3,
		DeckSlot4 = 4,
		DeckSlot5 = 5,
		DeckSlot6 = 6,
		DeckSlot7 = 7,
		BuildExpansion = 8,
		Reserved = 9,
		BuildFoundryUpgrade = 10,
		BuildStarforgeUpgrade = 11,
	}

	public const int NumSlots = 12; //Field offset: 0x0
	public AbilityGroup[] MappedSlots; //Field offset: 0x18
	[SerializeField]
	[Space(20)]
	private AbilityButton _deckSlot0; //Field offset: 0x20
	[SerializeField]
	private AbilityButton _deckSlot1; //Field offset: 0x24
	[SerializeField]
	private AbilityButton _deckSlot2; //Field offset: 0x28
	[SerializeField]
	private AbilityButton _deckSlot3; //Field offset: 0x2C
	[SerializeField]
	private AbilityButton _deckSlot4; //Field offset: 0x30
	[SerializeField]
	private AbilityButton _deckSlot5; //Field offset: 0x34
	[SerializeField]
	private AbilityButton _deckSlot6; //Field offset: 0x38
	[SerializeField]
	private AbilityButton _deckSlot7; //Field offset: 0x3C
	[SerializeField]
	private AbilityButton _buildExpansionButton; //Field offset: 0x40
	[SerializeField]
	private AbilityButton _upgradeFoundryButton; //Field offset: 0x44
	[SerializeField]
	private AbilityButton _upgradeStarforgeButton; //Field offset: 0x48

	public BuildPanel() { }

	private Slot ButtonToSlot(AbilityButton button) { }

	public AbilityGroup GetAbilityGroup(Slot slot) { }

	public override AbilityGroup GetAbilityGroup(AbilityButton button) { }

	public AbilityButton GetTechBuildingAbilityButton(TechBuilding building) { }

	public override bool IsValidButton(AbilityButton button) { }

	private AbilityButton SlotToButton(Slot slot) { }

}

