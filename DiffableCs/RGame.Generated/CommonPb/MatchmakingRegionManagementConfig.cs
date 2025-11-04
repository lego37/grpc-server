namespace CommonPb;

public sealed class MatchmakingRegionManagementConfig : IMessage<MatchmakingRegionManagementConfig>, IMessage, IEquatable<MatchmakingRegionManagementConfig>, IDeepCloneable<MatchmakingRegionManagementConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingRegionManagementConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<MatchmakingRegionManagementConfig> _parser; //Field offset: 0x0
	public const int RegionMappingsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<MatchmakingRegionMapping> _repeated_regionMappings_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<MatchmakingRegionMapping> regionMappings_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingRegionManagementConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingRegionMapping> RegionMappings
	{
		 get { } //Length: 5
	}

	private static MatchmakingRegionManagementConfig() { }

	[DebuggerNonUserCode]
	public MatchmakingRegionManagementConfig() { }

	[DebuggerNonUserCode]
	public MatchmakingRegionManagementConfig(MatchmakingRegionManagementConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingRegionManagementConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingRegionManagementConfig other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MatchmakingRegionManagementConfig> get_Parser() { }

	public RepeatedField<MatchmakingRegionMapping> get_RegionMappings() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingRegionManagementConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

