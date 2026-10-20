namespace Uncapped;

public class StatSourceCollection
{
	private StatSourceCollectionKey _key; //Field offset: 0x10
	private Dictionary<CriterionStat, UInt64> _statSources; //Field offset: 0x20

	public StatSourceCollectionKey Key
	{
		 get { } //Length: 19
	}

	public StatSourceCollection() { }

	public StatSourceCollection(StatSourceCollectionKey key) { }

	public StatSourceCollection(StatSourceCollection collection) { }

	public void DebugClearProgression() { }

	public void DebugUpdateStat(CriterionStat stat, ulong value) { }

	public StatSourceCollectionKey get_Key() { }

	public ulong GetStatValue(CriterionStat stat) { }

	public void Update(StatSourceCollection collection) { }

}

