namespace Uncapped;

[CreateAssetMenu(fileName = "MapMarker", menuName = "Scriptable Objects/MapMarker", order = 1)]
public class MapMarkerDef : ScriptableObject
{
	[FormerlySerializedAs("TeamFilter")]
	public ArmyFilterType ArmyFilter; //Field offset: 0x18

	public MapMarkerDef() { }

}

