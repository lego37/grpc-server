namespace BugsnagUnity.Payload;

internal class SessionReport : Dictionary<String, Object>, IPayload
{
	[CompilerGenerated]
	private Uri <Endpoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private KeyValuePair<String, String>[] <Headers>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x60

	public override Uri Endpoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override KeyValuePair<String, String>[] Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override PayloadType PayloadType
	{
		 get { } //Length: 3
	}

	public SessionReport(Configuration configuration, Session session) { }

	public SessionReport(Configuration configuration, Dictionary<String, Object> cachedReport) { }

	[CompilerGenerated]
	public override Uri get_Endpoint() { }

	[CompilerGenerated]
	public override KeyValuePair<String, String>[] get_Headers() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override PayloadType get_PayloadType() { }

	public override Dictionary<String, Object> GetSerialisablePayload() { }

	[CompilerGenerated]
	public override void set_Endpoint(Uri value) { }

	[CompilerGenerated]
	public override void set_Headers(KeyValuePair<String, String>[] value) { }

	[CompilerGenerated]
	public override void set_Id(string value) { }

	private void SetRequestInfo(Configuration configuration) { }

}

