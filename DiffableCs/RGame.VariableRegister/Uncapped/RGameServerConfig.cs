namespace Uncapped;

public struct RGameServerConfig
{
	public string Name; //Field offset: 0x0
	public string Address; //Field offset: 0x8
	public int Port; //Field offset: 0x10
	public RGameVersionInfo ServiceApiVersion; //Field offset: 0x14
	public RGameBuild[] BuildAllowList; //Field offset: 0x20
	public RGameBuild MinBuildVersion; //Field offset: 0x28

}

