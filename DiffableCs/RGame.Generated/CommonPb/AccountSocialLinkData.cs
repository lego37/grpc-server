namespace CommonPb;

public sealed class AccountSocialLinkData : IMessage<AccountSocialLinkData>, IMessage, IEquatable<AccountSocialLinkData>, IDeepCloneable<AccountSocialLinkData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AccountSocialLinkData <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<AccountSocialLinkData> _parser; //Field offset: 0x0
	public const int SocialLinkTypeFieldNumber = 1; //Field offset: 0x0
	public const int LinkedAccountIdFieldNumber = 2; //Field offset: 0x0
	public const int AccessTokenFieldNumber = 3; //Field offset: 0x0
	public const int RefreshTokenFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkTypeFlag socialLinkType_; //Field offset: 0x18
	private string linkedAccountId_; //Field offset: 0x20
	private string accessToken_; //Field offset: 0x28
	private string refreshToken_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public string AccessToken
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public string LinkedAccountId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<AccountSocialLinkData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public string RefreshToken
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public SocialLinkTypeFlag SocialLinkType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static AccountSocialLinkData() { }

	[DebuggerNonUserCode]
	public AccountSocialLinkData() { }

	[DebuggerNonUserCode]
	public AccountSocialLinkData(AccountSocialLinkData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AccountSocialLinkData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AccountSocialLinkData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_AccessToken() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LinkedAccountId() { }

	public static MessageParser<AccountSocialLinkData> get_Parser() { }

	public string get_RefreshToken() { }

	public SocialLinkTypeFlag get_SocialLinkType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AccountSocialLinkData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AccessToken(string value) { }

	public void set_LinkedAccountId(string value) { }

	public void set_RefreshToken(string value) { }

	public void set_SocialLinkType(SocialLinkTypeFlag value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

