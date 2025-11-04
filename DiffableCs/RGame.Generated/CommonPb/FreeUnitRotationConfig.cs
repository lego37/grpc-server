namespace CommonPb;

public sealed class FreeUnitRotationConfig : IMessage<FreeUnitRotationConfig>, IMessage, IEquatable<FreeUnitRotationConfig>, IDeepCloneable<FreeUnitRotationConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FreeUnitRotationConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<FreeUnitRotationConfig> _parser; //Field offset: 0x0
	public const int UnitListFieldNumber = 1; //Field offset: 0x0
	public const int UnixTimeStartSecondsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_unitList_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> unitList_; //Field offset: 0x18
	private long unixTimeStartSeconds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<FreeUnitRotationConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> UnitList
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long UnixTimeStartSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static FreeUnitRotationConfig() { }

	[DebuggerNonUserCode]
	public FreeUnitRotationConfig() { }

	[DebuggerNonUserCode]
	public FreeUnitRotationConfig(FreeUnitRotationConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override FreeUnitRotationConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(FreeUnitRotationConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<FreeUnitRotationConfig> get_Parser() { }

	public RepeatedField<UInt32> get_UnitList() { }

	public long get_UnixTimeStartSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(FreeUnitRotationConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_UnixTimeStartSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

