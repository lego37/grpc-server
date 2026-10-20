namespace Uncapped;

public class StatSourceCollections
{
	private Dictionary<StatSourceCollectionKey, StatSourceCollection> _collections; //Field offset: 0x10
	private StatSourceCollectionKey _globalKey; //Field offset: 0x18

	public StatSourceCollections() { }

	public void DebugClearProgression() { }

	public void FromProto(LoginResponse message) { }

	public StatSourceCollection GetCollectionByKey(StatSourceCollectionKey key) { }

	public StatSourceCollection GetGlobalCollection() { }

	public void UpdateState(PlayerProgression progression) { }

	private void UpdateStatSource(StatSourceCollection collection) { }

}

