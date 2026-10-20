namespace DataPb;

public sealed class GetAccountSocialLinkDataResponse : IMessage<GetAccountSocialLinkDataResponse>, IMessage, IEquatable<GetAccountSocialLinkDataResponse>, IDeepCloneable<GetAccountSocialLinkDataResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetAccountSocialLinkDataResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GetAccountSocialLinkDataResponse> _parser; //Field offset: 0x0
	public const int PlayerSocialLinksFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerSocialLinks playerSocialLinks_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetAccountSocialLinkDataResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerSocialLinks PlayerSocialLinks
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GetAccountSocialLinkDataResponse() { }

	[DebuggerNonUserCode]
	public GetAccountSocialLinkDataResponse() { }

	[DebuggerNonUserCode]
	public GetAccountSocialLinkDataResponse(GetAccountSocialLinkDataResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetAccountSocialLinkDataResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetAccountSocialLinkDataResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GetAccountSocialLinkDataResponse> get_Parser() { }

	public PlayerSocialLinks get_PlayerSocialLinks() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetAccountSocialLinkDataResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerSocialLinks(PlayerSocialLinks value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

