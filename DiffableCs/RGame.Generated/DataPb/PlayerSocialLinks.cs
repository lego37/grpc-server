namespace DataPb;

public sealed class PlayerSocialLinks : IMessage<PlayerSocialLinks>, IMessage, IEquatable<PlayerSocialLinks>, IDeepCloneable<PlayerSocialLinks>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerSocialLinks <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<PlayerSocialLinks> _parser; //Field offset: 0x0
	public const int AccountSocialLinksFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<AccountSocialLinkData> _repeated_accountSocialLinks_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AccountSocialLinkData> accountSocialLinks_; //Field offset: 0x18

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
	public static MessageParser<PlayerSocialLinks> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static PlayerSocialLinks() { }

	[DebuggerNonUserCode]
	public PlayerSocialLinks() { }

	[DebuggerNonUserCode]
	public PlayerSocialLinks(PlayerSocialLinks other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerSocialLinks Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerSocialLinks other) { }

	public RepeatedField<AccountSocialLinkData> get_AccountSocialLinks() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerSocialLinks> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerSocialLinks other) { }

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

