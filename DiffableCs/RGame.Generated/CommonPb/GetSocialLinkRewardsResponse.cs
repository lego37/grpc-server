namespace CommonPb;

public sealed class GetSocialLinkRewardsResponse : IMessage<GetSocialLinkRewardsResponse>, IMessage, IEquatable<GetSocialLinkRewardsResponse>, IDeepCloneable<GetSocialLinkRewardsResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetSocialLinkRewardsResponse <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<GetSocialLinkRewardsResponse> _parser; //Field offset: 0x0
	public const int ActiveSocialLinksFieldNumber = 1; //Field offset: 0x0
	public const int UpdatedSocialLinksFieldNumber = 2; //Field offset: 0x0
	public const int SocialLinkDropListsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<AccountSocialLinkData> _repeated_updatedSocialLinks_codec; //Field offset: 0x8
	private static readonly FieldCodec<SocialLinkDropList> _repeated_socialLinkDropLists_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong activeSocialLinks_; //Field offset: 0x18
	private readonly RepeatedField<AccountSocialLinkData> updatedSocialLinks_; //Field offset: 0x20
	private readonly RepeatedField<SocialLinkDropList> socialLinkDropLists_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public ulong ActiveSocialLinks
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetSocialLinkRewardsResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<SocialLinkDropList> SocialLinkDropLists
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AccountSocialLinkData> UpdatedSocialLinks
	{
		 get { } //Length: 5
	}

	private static GetSocialLinkRewardsResponse() { }

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsResponse() { }

	[DebuggerNonUserCode]
	public GetSocialLinkRewardsResponse(GetSocialLinkRewardsResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetSocialLinkRewardsResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GetSocialLinkRewardsResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ulong get_ActiveSocialLinks() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GetSocialLinkRewardsResponse> get_Parser() { }

	public RepeatedField<SocialLinkDropList> get_SocialLinkDropLists() { }

	public RepeatedField<AccountSocialLinkData> get_UpdatedSocialLinks() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetSocialLinkRewardsResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ActiveSocialLinks(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

