namespace Uncapped;

[Extension]
public static class AudioLocalizationHelpers
{
	public const string UnsetTableName = "<unset>"; //Field offset: 0x0
	public const string SoundCollectionTablePrefix = "LSC_"; //Field offset: 0x0
	public const string ScriptTextTablePrefix = "Script_"; //Field offset: 0x0

	[Extension]
	public static string GenerateLocTableName(AudioLocTable table) { }

	[Extension]
	public static string GenerateLocTableNameForScriptTextTable(AudioLocTable table) { }

}

