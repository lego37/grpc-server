namespace Uncapped;

[Extension]
public static class VarSerializationExtensions
{

	[Extension]
	public static AssetReference Deserialize(AssetReference dst, TomlString src) { }

	[Extension]
	public static String[] Deserialize(String[] dst, TomlArray src) { }

	[Extension]
	public static Int32[] Deserialize(Int32[] dst, TomlArray src) { }

	[Extension]
	public static Tuple<Int32, Int32> Deserialize(Tuple<Int32, Int32> dst, TomlArray src) { }

	[Extension]
	public static RefreshRate Deserialize(RefreshRate dst, TomlArray src) { }

	[Extension]
	public static List<Vector2> Deserialize(List<Vector2> dst, TomlArray src) { }

	[Extension]
	public static RGameEnvironment Deserialize(RGameEnvironment env, TomlTable table) { }

	[Extension]
	public static TomlString Serialize(AssetReference src) { }

	[Extension]
	public static TomlArray Serialize(String[] src) { }

	[Extension]
	public static TomlArray Serialize(Int32[] src) { }

	[Extension]
	public static TomlArray Serialize(Tuple<Int32, Int32> src) { }

	[Extension]
	public static TomlArray Serialize(RefreshRate src) { }

	[Extension]
	public static TomlArray Serialize(List<Vector2> src) { }

	[Extension]
	public static TomlTable Serialize(RGameEnvironment env) { }

}

