namespace BusinessIntelligencePb;

public sealed class SessionStartTable : IMessage<SessionStartTable>, IMessage, IEquatable<SessionStartTable>, IDeepCloneable<SessionStartTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SessionStartTable <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SessionStartTable> _parser; //Field offset: 0x0
	public const int AEntitlementsFieldNumber = 1; //Field offset: 0x0
	public const int JExperimentsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UInt64> _repeated_aEntitlements_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt64> aEntitlements_; //Field offset: 0x18
	private string jExperiments_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<UInt64> AEntitlements
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string JExperiments
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<SessionStartTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static SessionStartTable() { }

	[DebuggerNonUserCode]
	public SessionStartTable() { }

	[DebuggerNonUserCode]
	public SessionStartTable(SessionStartTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SessionStartTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SessionStartTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt64> get_AEntitlements() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_JExperiments() { }

	public static MessageParser<SessionStartTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SessionStartTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_JExperiments(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

