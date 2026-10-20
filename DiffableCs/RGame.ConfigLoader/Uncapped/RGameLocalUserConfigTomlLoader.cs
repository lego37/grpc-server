namespace Uncapped;

public class RGameLocalUserConfigTomlLoader : RGameConfigTomlLoaderBase
{
	private const string ResolutionHeightKey = "Screenmanager Resolution Height"; //Field offset: 0x0
	private const string ResolutionWidthKey = "Screenmanager Resolution Width"; //Field offset: 0x0
	private const string ScreenModeKey = "Screenmanager Fullscreen mode"; //Field offset: 0x0
	private static RGameLocalUserConfigTomlLoader InstanceInternal; //Field offset: 0x0
	private static readonly string ConfigFileLocation; //Field offset: 0x8

	public virtual IDType ID
	{
		 get { } //Length: 6
	}

	public static RGameLocalUserConfigTomlLoader Instance
	{
		 get { } //Length: 419
	}

	private static RGameLocalUserConfigTomlLoader() { }

	public RGameLocalUserConfigTomlLoader() { }

	public virtual IDType get_ID() { }

	public static RGameLocalUserConfigTomlLoader get_Instance() { }

	public static bool GetConfigFileLocation(out string outFilePath) { }

	public virtual string GetFileLocation() { }

	public static void RegisterReaderWriter() { }

	public void ResetAllUserSettings() { }

	public void ResetReturningPlayerUserSettings() { }

	public static void ResetUserGraphicsSettings() { }

}

