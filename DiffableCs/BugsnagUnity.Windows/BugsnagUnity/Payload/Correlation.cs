namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(1)]
public class Correlation : PayloadContainer
{
	private const string TRACE_ID_KEY = "traceId"; //Field offset: 0x0
	private const string SPAN_ID_KEY = "spanId"; //Field offset: 0x0

	public string SpanId
	{
		 get { } //Length: 136
		 set { } //Length: 131
	}

	public string TraceId
	{
		 get { } //Length: 136
		 set { } //Length: 131
	}

	internal Correlation(string traceId, string spanId) { }

	public string get_SpanId() { }

	public string get_TraceId() { }

	public void set_SpanId(string value) { }

	public void set_TraceId(string value) { }

}

