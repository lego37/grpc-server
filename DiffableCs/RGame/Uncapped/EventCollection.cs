namespace Uncapped;

public class EventCollection : IntegerElement<EventCollection, EventCollectionTable>
{
	public IntKey<EventCollectionLabel>[] Labels; //Field offset: 0x18
	public string Comment; //Field offset: 0x20
	public AssetReference EventConfigAsset; //Field offset: 0x28

	public EventCollection() { }

	public virtual string GetName() { }

}

