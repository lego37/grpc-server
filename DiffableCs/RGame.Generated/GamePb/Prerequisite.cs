namespace GamePb;

public sealed class Prerequisite : IMessage<Prerequisite>, IMessage, IEquatable<Prerequisite>, IDeepCloneable<Prerequisite>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Prerequisite <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<Prerequisite> _parser; //Field offset: 0x0
	public const int TechBuildingFieldNumber = 1; //Field offset: 0x0
	public const int TechTierFieldNumber = 2; //Field offset: 0x0
	public const int LabelFilterFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint techBuilding_; //Field offset: 0x18
	private uint techTier_; //Field offset: 0x1C
	private LabelFilter labelFilter_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public LabelFilter LabelFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<Prerequisite> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint TechBuilding
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint TechTier
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static Prerequisite() { }

	[DebuggerNonUserCode]
	public Prerequisite() { }

	[DebuggerNonUserCode]
	public Prerequisite(Prerequisite other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Prerequisite Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Prerequisite other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public LabelFilter get_LabelFilter() { }

	public static MessageParser<Prerequisite> get_Parser() { }

	public uint get_TechBuilding() { }

	public uint get_TechTier() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Prerequisite other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_LabelFilter(LabelFilter value) { }

	public void set_TechBuilding(uint value) { }

	public void set_TechTier(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

