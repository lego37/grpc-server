namespace UnityEngine.Rendering.HighDefinition;

internal static class HDBakingUtilities
{
	internal enum SceneObjectCategory
	{
		ReflectionProbe = 0,
	}

	private const string k_HDProbeAssetFormat = "{0}-{1}.exr"; //Field offset: 0x0
	private static readonly Regex k_HDProbeAssetRegex; //Field offset: 0x0

	private static HDBakingUtilities() { }

	public static void CreateParentDirectoryIfMissing(string path) { }

	public static string GetBakedTextureDirectory(Scene scene) { }

	public static string GetBakedTextureFilePath(HDProbe probe) { }

	public static string GetBakedTextureFilePath(ProbeType probeType, int index, Scene scene) { }

	public static string HDProbeAssetPattern(ProbeType type) { }

	public static bool TryDeserializeFromDisk(string filePath, out T renderData) { }

	public static bool TryParseBakedProbeAssetFileName(string filename, out ProbeType type, out int index) { }

	public static bool TrySerializeToDisk(T renderData, string filePath) { }

}

