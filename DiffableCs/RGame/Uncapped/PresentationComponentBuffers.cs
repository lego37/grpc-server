namespace Uncapped;

public class PresentationComponentBuffers
{
	public NativeSparseDataSet<Vector3> InterpolatedPositions; //Field offset: 0x10
	public IReadOnlyComponentBuffer<CachedLabelSet`1<PresentationLabelType>> CurrentPresentationLabels; //Field offset: 0x18
	public IReadOnlyComponentBuffer<CachedLabelSet`1<PresentationLabelType>> PreviousPresentationLabels; //Field offset: 0x20
	public IReadOnlyComponentBuffer<UnitFadeRecord> UnitFadeRecords; //Field offset: 0x28

	public PresentationComponentBuffers() { }

}

