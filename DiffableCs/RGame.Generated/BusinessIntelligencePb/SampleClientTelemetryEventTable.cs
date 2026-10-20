namespace BusinessIntelligencePb;

public sealed class SampleClientTelemetryEventTable : IMessage<SampleClientTelemetryEventTable>, IMessage, IEquatable<SampleClientTelemetryEventTable>, IDeepCloneable<SampleClientTelemetryEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SampleClientTelemetryEventTable <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SampleClientTelemetryEventTable> _parser; //Field offset: 0x0
	public const int NSteamIdFieldNumber = 1; //Field offset: 0x0
	public const int BSampleDataFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong nSteamId_; //Field offset: 0x18
	private bool bSampleData_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public bool BSampleData
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public ulong NSteamId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<SampleClientTelemetryEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static SampleClientTelemetryEventTable() { }

	[DebuggerNonUserCode]
	public SampleClientTelemetryEventTable() { }

	[DebuggerNonUserCode]
	public SampleClientTelemetryEventTable(SampleClientTelemetryEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SampleClientTelemetryEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SampleClientTelemetryEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_BSampleData() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_NSteamId() { }

	public static MessageParser<SampleClientTelemetryEventTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SampleClientTelemetryEventTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BSampleData(bool value) { }

	public void set_NSteamId(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

