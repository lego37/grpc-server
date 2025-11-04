namespace UnityEngine.Rendering.HighDefinition;

public class ScalableSettingSchema
{
	internal static readonly Dictionary<ScalableSettingSchemaId, ScalableSettingSchema> Schemas; //Field offset: 0x0
	public readonly GUIContent[] levelNames; //Field offset: 0x10

	public int levelCount
	{
		 get { } //Length: 26
	}

	private static ScalableSettingSchema() { }

	public ScalableSettingSchema(GUIContent[] levelNames) { }

	public int get_levelCount() { }

	internal static ScalableSettingSchema GetSchemaOrNull(ScalableSettingSchemaId id) { }

	internal static ScalableSettingSchema GetSchemaOrNull(Nullable<ScalableSettingSchemaId> id) { }

}

