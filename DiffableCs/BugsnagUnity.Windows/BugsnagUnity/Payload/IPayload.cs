namespace BugsnagUnity.Payload;

public interface IPayload
{

	public Uri Endpoint
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public KeyValuePair<String, String>[] Headers
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public PayloadType PayloadType
	{
		 get { } //Length: 0
	}

	public Uri get_Endpoint() { }

	public KeyValuePair<String, String>[] get_Headers() { }

	public string get_Id() { }

	public PayloadType get_PayloadType() { }

	public Dictionary<String, Object> GetSerialisablePayload() { }

	public void set_Endpoint(Uri value) { }

	public void set_Headers(KeyValuePair<String, String>[] value) { }

	public void set_Id(string value) { }

}

