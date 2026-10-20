namespace Uncapped;

public class PresentationLabelCache : ILabelAccess<PresentationLabelType>
{
	private struct LabelSetAlgebra
	{
		public CachedLabel<PresentationLabelType> LabelToAdd; //Field offset: 0x0
		public CachedLabelSet<PresentationLabelType> SetAddedTo; //Field offset: 0x4
		public CachedLabelSet<PresentationLabelType> ResultingSet; //Field offset: 0x8

	}

	private class LabelSetAlgebraComaprer : IComparer<LabelSetAlgebra>
	{

		public LabelSetAlgebraComaprer() { }

		public override int Compare(LabelSetAlgebra x, LabelSetAlgebra y) { }

	}

	private int _lastSyncedSetCount; //Field offset: 0x10
	private List<Int32> _simToPresSetMap; //Field offset: 0x18
	private SparseSet _workingLabelSet; //Field offset: 0x20
	private LabelSetCache<SimPresentationLabelType> _simPresentationLabelsCache; //Field offset: 0x28
	private LabelSetCache<PresentationLabelType> _presentationLabelsCache; //Field offset: 0x30
	private LabelSetAlgebraComaprer _algebraComparer; //Field offset: 0x38
	private List<LabelSetAlgebra> _setAlgebra; //Field offset: 0x40

	public static CachedLabelSet<PresentationLabelType> EmptySet
	{
		 get { } //Length: 83
	}

	public PresentationLabelCache(LabelSetCache<SimPresentationLabelType> simFedCache) { }

	public CachedLabelSet<PresentationLabelType> AddToSet(CachedLabel<PresentationLabelType> label, CachedLabelSet<SimPresentationLabelType> setID) { }

	public CachedLabelSet<PresentationLabelType> AddToSet(CachedLabel<PresentationLabelType> label, CachedLabelSet<PresentationLabelType> setID) { }

	public void Clear() { }

	public static CachedLabelSet<PresentationLabelType> get_EmptySet() { }

	public override IReadOnlySparseSet GetLabels(CachedLabelSet<PresentationLabelType> setID) { }

	public CachedLabelSet<PresentationLabelType> MapToPresentation(CachedLabelSet<SimPresentationLabelType> setID) { }

	public bool SetContains(CachedLabelSet<PresentationLabelType> setID, CachedLabel<PresentationLabelType> label) { }

	public bool SetContains(CachedLabelSet<SimPresentationLabelType> setID, CachedLabel<PresentationLabelType> label) { }

	public void SyncSimFedLabels() { }

}

