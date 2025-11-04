namespace Uncapped.Signals;

public struct HealthPresenterInitializedSignal
{
	public uint EntityId; //Field offset: 0x0
	public HealthPresentationLabelCondition[] Timeline; //Field offset: 0x8
	public IntKey<PresentationLabel> ImmunityLabel; //Field offset: 0x10
	public IntKey<PresentationLabel> HitLabel; //Field offset: 0x14

}

