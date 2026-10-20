namespace Uncapped;

public class SimDeck : IDeckSlotToEntity
{
	public UInt32[] UnitIDs; //Field offset: 0x10
	public UInt32[] AbilityIDs; //Field offset: 0x18
	public IntKey<CosmeticItem>[] CosmeticItemKeys; //Field offset: 0x20

	public SimDeck() { }

	public override EntityConfig GetEntityByDeckSlotId(StaticGameData staticGameData, int deckSlot) { }

	public virtual string ToString() { }

}

