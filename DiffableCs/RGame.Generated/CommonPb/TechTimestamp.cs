namespace CommonPb;

public sealed class TechTimestamp : IMessage<TechTimestamp>, IMessage, IEquatable<TechTimestamp>, IDeepCloneable<TechTimestamp>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TechTimestamp <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<TechTimestamp> _parser; //Field offset: 0x0
	public const int TechBuildingFieldNumber = 1; //Field offset: 0x0
	public const int TechTierFieldNumber = 2; //Field offset: 0x0
	public const int FrameFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private TechBuilding techBuilding_; //Field offset: 0x18
	private TechTier techTier_; //Field offset: 0x1C
	private int frame_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int Frame
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<TechTimestamp> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public TechBuilding TechBuilding
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public TechTier TechTier
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static TechTimestamp() { }

	[DebuggerNonUserCode]
	public TechTimestamp() { }

	[DebuggerNonUserCode]
	public TechTimestamp(TechTimestamp other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TechTimestamp Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(TechTimestamp other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_Frame() { }

	public static MessageParser<TechTimestamp> get_Parser() { }

	public TechBuilding get_TechBuilding() { }

	public TechTier get_TechTier() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TechTimestamp other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Frame(int value) { }

	public void set_TechBuilding(TechBuilding value) { }

	public void set_TechTier(TechTier value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

