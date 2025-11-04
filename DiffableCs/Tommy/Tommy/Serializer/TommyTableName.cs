namespace Tommy.Serializer;

[AttributeUsage(AttributeTargets::Class (4))]
public class TommyTableName : Attribute
{
	[CompilerGenerated]
	private readonly string <TableName>k__BackingField; //Field offset: 0x10

	public string TableName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TommyTableName(string tableName) { }

	[CompilerGenerated]
	public string get_TableName() { }

}

