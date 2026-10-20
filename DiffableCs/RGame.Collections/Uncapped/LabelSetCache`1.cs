namespace Uncapped;

public class LabelSetCache : ILabelAccess<TType>
{
	private static TType TypeProvider; //Field offset: 0x0
	public static CachedLabelSet<TType> EmptySet; //Field offset: 0x0
	private List<String> _stringStorage; //Field offset: 0x0
	private List<IReadOnlySparseSet> _setIndexStorage; //Field offset: 0x0

	public int SetCount
	{
		 get { } //Length: 65
	}

	public IReadOnlyList<String> StringStorage
	{
		 get { } //Length: 5
	}

	public static uint Type
	{
		 get { } //Length: 150
	}

	private static LabelSetCache`1() { }

	public LabelSetCache`1() { }

	public override void Clear() { }

	internal CachedLabelSet<TType> FindOrRegisterSet(IReadOnlySparseSet setID) { }

	public int get_SetCount() { }

	public IReadOnlyList<String> get_StringStorage() { }

	public static uint get_Type() { }

	public override IReadOnlySparseSet GetLabels(CachedLabelSet<TType> setID) { }

	public void ReadLabels(LabelSets sets) { }

	public bool SetContains(CachedLabelSet<TType> setID, CachedLabel<TType> label) { }

}

