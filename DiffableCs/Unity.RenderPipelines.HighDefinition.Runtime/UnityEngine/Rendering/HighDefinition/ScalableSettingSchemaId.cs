namespace UnityEngine.Rendering.HighDefinition;

public struct ScalableSettingSchemaId : IEquatable<ScalableSettingSchemaId>
{
	public static readonly ScalableSettingSchemaId With3Levels; //Field offset: 0x0
	public static readonly ScalableSettingSchemaId With4Levels; //Field offset: 0x8
	[SerializeField]
	private string m_Id; //Field offset: 0x0

	private static ScalableSettingSchemaId() { }

	internal ScalableSettingSchemaId(string id) { }

	public override bool Equals(ScalableSettingSchemaId other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

