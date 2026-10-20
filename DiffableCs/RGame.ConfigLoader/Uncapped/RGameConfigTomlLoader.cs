namespace Uncapped;

public class RGameConfigTomlLoader : RGameConfigTomlLoaderBase
{
	private static RGameConfigTomlLoader InstanceInternal; //Field offset: 0x0
	private static readonly String[] ConfigFileLocations; //Field offset: 0x8

	public virtual IDType ID
	{
		 get { } //Length: 6
	}

	public static RGameConfigTomlLoader Instance
	{
		 get { } //Length: 419
	}

	private static RGameConfigTomlLoader() { }

	public RGameConfigTomlLoader() { }

	public virtual IDType get_ID() { }

	public static RGameConfigTomlLoader get_Instance() { }

	public static bool GetConfigFileLocation(out string outFilePath) { }

	public virtual string GetFileLocation() { }

	public static void RegisterReaderWriter() { }

	public virtual void Save(bool force = false) { }

}

