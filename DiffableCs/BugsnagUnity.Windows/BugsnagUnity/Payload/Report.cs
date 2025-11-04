namespace BugsnagUnity.Payload;

public class Report : Dictionary<String, Object>, IPayload
{
	[CompilerGenerated]
	private Uri <Endpoint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private KeyValuePair<String, String>[] <Headers>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <Ignored>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x68
	internal Event Event; //Field offset: 0x70

	internal string Context
	{
		internal get { } //Length: 27
	}

	public override Uri Endpoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	internal List<IError> Exceptions
	{
		internal get { } //Length: 30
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

	internal bool Ignored
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal bool IsHandled
	{
		internal get { } //Length: 165
	}

	internal HandledState OriginalSeverity
	{
		internal get { } //Length: 27
	}

	public override PayloadType PayloadType
	{
		 get { } //Length: 6
	}

	internal Session Session
	{
		internal get { } //Length: 27
	}

	internal Report(Configuration configuration, Dictionary<String, Object> serialisedPayload) { }

	internal Report(Configuration configuration, Event event) { }

	internal void ApplyEventsArray() { }

	internal string get_Context() { }

	[CompilerGenerated]
	public override Uri get_Endpoint() { }

	internal List<IError> get_Exceptions() { }

	[CompilerGenerated]
	public override KeyValuePair<String, String>[] get_Headers() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	internal bool get_Ignored() { }

	internal bool get_IsHandled() { }

	internal HandledState get_OriginalSeverity() { }

	public override PayloadType get_PayloadType() { }

	internal Session get_Session() { }

	public override Dictionary<String, Object> GetSerialisablePayload() { }

	public void Ignore() { }

	[CompilerGenerated]
	public override void set_Endpoint(Uri value) { }

	[CompilerGenerated]
	public override void set_Headers(KeyValuePair<String, String>[] value) { }

	[CompilerGenerated]
	public override void set_Id(string value) { }

	[CompilerGenerated]
	private void set_Ignored(bool value) { }

}

