namespace Uncapped;

public class AIS_GameTrackingReport
{
	public long TotalPlaySeconds; //Field offset: 0x10
	public long TotalRecharge; //Field offset: 0x18
	public DateTime StartTime; //Field offset: 0x20
	public DateTime EndTime; //Field offset: 0x28

	public AIS_GameTrackingReport(AIS_GameTrackingReport proto) { }

	public void FromProto(AIS_GameTrackingReport proto) { }

}

