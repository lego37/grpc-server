namespace Sirenix.Utilities;

public static class GlobalConfigUtility
{
	private static T instance; //Field offset: 0x0

	public static bool HasInstanceLoaded
	{
		 get { } //Length: 257
	}

	public static bool get_HasInstanceLoaded() { }

	public static T GetInstance(string defaultAssetFolderPath, string defaultFileNameWithoutExtension = null) { }

	internal static void LoadInstanceIfAssetExists(string assetPath, string defaultFileNameWithoutExtension = null) { }

}

