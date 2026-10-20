namespace CommonPb;

public sealed class AnalyticsUIActions : IMessage<AnalyticsUIActions>, IMessage, IEquatable<AnalyticsUIActions>, IDeepCloneable<AnalyticsUIActions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AnalyticsUIActions <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<AnalyticsUIActions> _parser; //Field offset: 0x0
	public const int JPingsFieldNumber = 1; //Field offset: 0x0
	public const int JSpraysFieldNumber = 2; //Field offset: 0x0
	public const int JEmotesFieldNumber = 3; //Field offset: 0x0
	public const int JIntelBarActionsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<AnalyticsPlayerPing> _repeated_jPings_codec; //Field offset: 0x8
	private static readonly FieldCodec<AnalyticsPlayerSpray> _repeated_jSprays_codec; //Field offset: 0x10
	private static readonly FieldCodec<AnalyticsPlayerEmote> _repeated_jEmotes_codec; //Field offset: 0x18
	private static readonly FieldCodec<AnalyticsPlayerIntelligenceBarAction> _repeated_jIntelBarActions_codec; //Field offset: 0x20
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AnalyticsPlayerPing> jPings_; //Field offset: 0x18
	private readonly RepeatedField<AnalyticsPlayerSpray> jSprays_; //Field offset: 0x20
	private readonly RepeatedField<AnalyticsPlayerEmote> jEmotes_; //Field offset: 0x28
	private readonly RepeatedField<AnalyticsPlayerIntelligenceBarAction> jIntelBarActions_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<AnalyticsPlayerEmote> JEmotes
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AnalyticsPlayerIntelligenceBarAction> JIntelBarActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AnalyticsPlayerPing> JPings
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AnalyticsPlayerSpray> JSprays
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AnalyticsUIActions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AnalyticsUIActions() { }

	[DebuggerNonUserCode]
	public AnalyticsUIActions() { }

	[DebuggerNonUserCode]
	public AnalyticsUIActions(AnalyticsUIActions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AnalyticsUIActions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AnalyticsUIActions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<AnalyticsPlayerEmote> get_JEmotes() { }

	public RepeatedField<AnalyticsPlayerIntelligenceBarAction> get_JIntelBarActions() { }

	public RepeatedField<AnalyticsPlayerPing> get_JPings() { }

	public RepeatedField<AnalyticsPlayerSpray> get_JSprays() { }

	public static MessageParser<AnalyticsUIActions> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AnalyticsUIActions other) { }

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

