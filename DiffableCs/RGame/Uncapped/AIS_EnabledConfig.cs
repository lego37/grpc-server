namespace Uncapped;

public struct AIS_EnabledConfig
{
	public bool TimeLimit; //Field offset: 0x0
	public bool PayLimit; //Field offset: 0x1
	public bool TrackingReport; //Field offset: 0x2
	public bool SocialAuthZ; //Field offset: 0x3

	public void FromProto(AIS_EnabledConf proto) { }

	public void Reset() { }

}

