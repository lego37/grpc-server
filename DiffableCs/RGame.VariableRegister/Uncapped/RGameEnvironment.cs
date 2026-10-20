namespace Uncapped;

public struct RGameEnvironment
{
	internal enum EnviornmentLoadMode
	{
		Local = 0,
		Remote = 1,
	}

	public string Name; //Field offset: 0x0
	public RGameServerConfig FrontConfig; //Field offset: 0x8
	public bool IsValid; //Field offset: 0x38
	public bool Default; //Field offset: 0x39

	public RGameEnvironment(string name, RGameServerConfig frontConfig, bool valid = false, bool defaultEnv = false) { }

}

