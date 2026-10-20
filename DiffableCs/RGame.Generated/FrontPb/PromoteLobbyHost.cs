namespace FrontPb;

public sealed class PromoteLobbyHost : IMessage<PromoteLobbyHost>, IMessage, IEquatable<PromoteLobbyHost>, IDeepCloneable<PromoteLobbyHost>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PromoteLobbyHost <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<PromoteLobbyHost> _parser; //Field offset: 0x0
	public const int NewHostFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName newHost_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName NewHost
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<PromoteLobbyHost> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static PromoteLobbyHost() { }

	[DebuggerNonUserCode]
	public PromoteLobbyHost() { }

	[DebuggerNonUserCode]
	public PromoteLobbyHost(PromoteLobbyHost other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PromoteLobbyHost Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(PromoteLobbyHost other) { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerHandleWithName get_NewHost() { }

	public static MessageParser<PromoteLobbyHost> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PromoteLobbyHost other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_NewHost(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

