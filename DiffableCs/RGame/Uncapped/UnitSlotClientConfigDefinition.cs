namespace Uncapped;

[CreateAssetMenu(fileName = "UnitSlotClientConfigDefinition", menuName = "Scriptable Objects/UnitSlotClientConfiguration")]
public class UnitSlotClientConfigDefinition : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public DeckSlotFlags deckSlot; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <GetSlotVisuals>b__0(SlotVisuals s) { }

	}

	internal class SlotVisuals
	{
		public DeckSlotFlags Slot; //Field offset: 0x10
		public LocalizedString Name; //Field offset: 0x18
		public Sprite Sprite; //Field offset: 0x20

		public SlotVisuals() { }

	}

	[SerializeField]
	private List<SlotVisuals> _slots; //Field offset: 0x18

	public UnitSlotClientConfigDefinition() { }

	public DeckSlotFlags GetSlotForTechInfo(TechBuilding techBuilding, TechTier techTier) { }

	public SlotVisuals GetSlotVisuals(DeckSlotFlags deckSlot) { }

	public SlotVisuals GetSlotVisuals(TechBuilding techBuilding, TechTier techTier) { }

	protected void OnValidate() { }

}

