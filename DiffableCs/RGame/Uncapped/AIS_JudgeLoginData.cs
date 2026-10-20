namespace Uncapped;

public class AIS_JudgeLoginData
{
	public bool IsAdult; //Field offset: 0x10
	public string AISCountry; //Field offset: 0x18
	public AIS_EnabledConfig EnabledConfig; //Field offset: 0x20
	public AIS_GameTrackingReport GameTrackingReport; //Field offset: 0x28

	public AIS_JudgeLoginData() { }

	public AIS_JudgeLoginData(JudgeLoginData data) { }

	public void FromProto(JudgeLoginData data) { }

}

