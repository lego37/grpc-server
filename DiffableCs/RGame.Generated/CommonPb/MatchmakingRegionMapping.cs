namespace CommonPb;

public sealed class MatchmakingRegionMapping : IMessage<MatchmakingRegionMapping>, IMessage, IEquatable<MatchmakingRegionMapping>, IDeepCloneable<MatchmakingRegionMapping>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingRegionMapping <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MatchmakingRegionMapping> _parser; //Field offset: 0x0
	public const int CountryFieldNumber = 1; //Field offset: 0x0
	public const int MatchmakingRegionFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Country country_; //Field offset: 0x18
	private Region matchmakingRegion_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public Country Country
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Region MatchmakingRegion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingRegionMapping> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static MatchmakingRegionMapping() { }

	[DebuggerNonUserCode]
	public MatchmakingRegionMapping() { }

	[DebuggerNonUserCode]
	public MatchmakingRegionMapping(MatchmakingRegionMapping other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingRegionMapping Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingRegionMapping other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public Region get_MatchmakingRegion() { }

	public static MessageParser<MatchmakingRegionMapping> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingRegionMapping other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Country(Country value) { }

	public void set_MatchmakingRegion(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

