namespace CommonPb;

public sealed class SocialLinkDropList : IMessage<SocialLinkDropList>, IMessage, IEquatable<SocialLinkDropList>, IDeepCloneable<SocialLinkDropList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SocialLinkDropList <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SocialLinkDropList> _parser; //Field offset: 0x0
	public const int SocialLinkTypeFieldNumber = 1; //Field offset: 0x0
	public const int SocialAccountUserIdFieldNumber = 2; //Field offset: 0x0
	public const int DropsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<SocialLinkDrop> _repeated_drops_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkTypeFlag socialLinkType_; //Field offset: 0x18
	private string socialAccountUserId_; //Field offset: 0x20
	private readonly RepeatedField<SocialLinkDrop> drops_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<SocialLinkDrop> Drops
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<SocialLinkDropList> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SocialAccountUserId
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

	private static SocialLinkDropList() { }

	[DebuggerNonUserCode]
	public SocialLinkDropList() { }

	[DebuggerNonUserCode]
	public SocialLinkDropList(SocialLinkDropList other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SocialLinkDropList Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SocialLinkDropList other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<SocialLinkDrop> get_Drops() { }

	public static MessageParser<SocialLinkDropList> get_Parser() { }

	public string get_SocialAccountUserId() { }

	public SocialLinkTypeFlag get_SocialLinkType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SocialLinkDropList other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SocialAccountUserId(string value) { }

	public void set_SocialLinkType(SocialLinkTypeFlag value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

