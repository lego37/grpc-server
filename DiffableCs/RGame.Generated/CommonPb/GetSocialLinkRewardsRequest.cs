namespace CommonPb;

public sealed class GetSocialLinkRewardsRequest : IMessage<GetSocialLinkRewardsRequest>, IMessage, IEquatable<GetSocialLinkRewardsRequest>, IDeepCloneable<GetSocialLinkRewardsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetSocialLinkRewardsRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GetSocialLinkRewardsRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int AccountSocialLinksFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<AccountSocialLinkData> _repeated_accountSocialLinks_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private readonly RepeatedField<AccountSocialLinkData> accountSocialLinks_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<AccountSocialLinkData> AccountSocialLinks
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetSocialLinkRewardsRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GetSocialLinkRewardsRequest() { }

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsRequest() { }

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsRequest(GetSocialLinkRewardsRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetSocialLinkRewardsRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GetSocialLinkRewardsRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<AccountSocialLinkData> get_AccountSocialLinks() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GetSocialLinkRewardsRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetSocialLinkRewardsRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

