namespace UnityEngine.Rendering.HighDefinition;

[DefaultMember("Item")]
public class ScalableSetting : ISerializationCallbackReceiver
{
	[SerializeField]
	private T[] m_Values; //Field offset: 0x0
	[SerializeField]
	private ScalableSettingSchemaId m_SchemaId; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 51
	}

	public ScalableSettingSchemaId schemaId
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public ScalableSetting`1(T[] values, ScalableSettingSchemaId schemaId) { }

	public T get_Item(int index) { }

	public ScalableSettingSchemaId get_schemaId() { }

	public void set_schemaId(ScalableSettingSchemaId value) { }

	public bool TryGet(int index, out T value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

