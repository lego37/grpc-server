namespace Doozy.Runtime.Common.ScriptableObjects;

public class SingletonRuntimeScriptableObject : ScriptableObject
{
	[ClearOnReload]
	private static T s_instance; //Field offset: 0x0

	private static string assetFileName
	{
		private get { } //Length: 102
	}

	private static string assetFilePath
	{
		private get { } //Length: 361
	}

	private static string assetFolderPath
	{
		private get { } //Length: 151
	}

	private static string fileName
	{
		private get { } //Length: 245
	}

	public static T instance
	{
		 get { } //Length: 1092
	}

	public SingletonRuntimeScriptableObject`1() { }

	private static string get_assetFileName() { }

	private static string get_assetFilePath() { }

	private static string get_assetFolderPath() { }

	private static string get_fileName() { }

	public static T get_instance() { }

}

