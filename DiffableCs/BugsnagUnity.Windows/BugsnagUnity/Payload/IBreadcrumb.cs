namespace BugsnagUnity.Payload;

public interface IBreadcrumb
{

	public string Message
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> Metadata
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<DateTimeOffset> Timestamp
	{
		 get { } //Length: 0
	}

	public BreadcrumbType Type
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_Message() { }

	public IDictionary<String, Object> get_Metadata() { }

	public Nullable<DateTimeOffset> get_Timestamp() { }

	public BreadcrumbType get_Type() { }

	public void set_Message(string value) { }

	public void set_Metadata(IDictionary<String, Object> value) { }

	public void set_Type(BreadcrumbType value) { }

}

