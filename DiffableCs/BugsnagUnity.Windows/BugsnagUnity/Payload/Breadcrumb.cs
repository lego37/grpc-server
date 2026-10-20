namespace BugsnagUnity.Payload;

public class Breadcrumb : PayloadContainer, IBreadcrumb
{
	private const string MESSAGE_KEY = "name"; //Field offset: 0x0
	private const string TIMESTAMP_KEY = "timestamp"; //Field offset: 0x0
	private const string METADATA_KEY = "metaData"; //Field offset: 0x0
	private const string TYPE_KEY = "type"; //Field offset: 0x0

	public override string Message
	{
		 get { } //Length: 113
		 set { } //Length: 131
	}

	public override IDictionary<String, Object> Metadata
	{
		 get { } //Length: 208
		 set { } //Length: 131
	}

	public override Nullable<DateTimeOffset> Timestamp
	{
		 get { } //Length: 180
		 set { } //Length: 187
	}

	public override BreadcrumbType Type
	{
		 get { } //Length: 123
		 set { } //Length: 207
	}

	internal Breadcrumb(Dictionary<String, Object> data) { }

	internal Breadcrumb(string message, string timestamp, string type, IDictionary<String, Object> metadata) { }

	internal Breadcrumb(string message, IDictionary<String, Object> metadata, BreadcrumbType type) { }

	internal static Breadcrumb FromReport(Report report) { }

	public override string get_Message() { }

	public override IDictionary<String, Object> get_Metadata() { }

	public override Nullable<DateTimeOffset> get_Timestamp() { }

	public override BreadcrumbType get_Type() { }

	internal static BreadcrumbType ParseBreadcrumbType(string name) { }

	public override void set_Message(string value) { }

	public override void set_Metadata(IDictionary<String, Object> value) { }

	public void set_Timestamp(Nullable<DateTimeOffset> value) { }

	public override void set_Type(BreadcrumbType value) { }

}

