namespace Uncapped.Signals;

public struct LocalArmyChangedSignal
{
	public uint ArmyId; //Field offset: 0x0
	public uint AllianceId; //Field offset: 0x4
	public bool PerspectiveChanged; //Field offset: 0x8
	public Perspective Perspective; //Field offset: 0xC

}

