namespace MagicaCloth2;

public struct TeamWindData
{
	public FixedList128Bytes<TeamWindInfo> windZoneList; //Field offset: 0x0
	public TeamWindInfo movingWind; //Field offset: 0x80

	public int ZoneCount
	{
		 get { } //Length: 76
	}

	public void AddOrReplaceWindZone(TeamWindInfo windInfo, in TeamWindData oldWindData) { }

	public void ClearZoneList() { }

	public int get_ZoneCount() { }

	public int IndexOf(int windId) { }

	public void RemoveWindZone(int windId) { }

}

