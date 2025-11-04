namespace Uncapped;

public struct Marker
{
	[FormerlySerializedAs("TeamId")]
	public uint ArmyId; //Field offset: 0x0
	public MapMarkerDef Id; //Field offset: 0x8
	public Transform Transform; //Field offset: 0x10

}

