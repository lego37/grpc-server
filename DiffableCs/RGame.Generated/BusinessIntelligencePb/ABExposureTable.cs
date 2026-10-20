namespace BusinessIntelligencePb;

public sealed class ABExposureTable : IMessage<ABExposureTable>, IMessage, IEquatable<ABExposureTable>, IDeepCloneable<ABExposureTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABExposureTable <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ABExposureTable> _parser; //Field offset: 0x0
	public const int SSteamIdFieldNumber = 1; //Field offset: 0x0
	public const int SGroupIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string sSteamId_; //Field offset: 0x18
	private string sGroupId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABExposureTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SGroupId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SSteamId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static ABExposureTable() { }

	[DebuggerNonUserCode]
	public ABExposureTable() { }

	[DebuggerNonUserCode]
	public ABExposureTable(ABExposureTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABExposureTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABExposureTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ABExposureTable> get_Parser() { }

	public string get_SGroupId() { }

	public string get_SSteamId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABExposureTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SGroupId(string value) { }

	public void set_SSteamId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

