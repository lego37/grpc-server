namespace CommonPb;

public sealed class SocialLinkDrop : IMessage<SocialLinkDrop>, IMessage, IEquatable<SocialLinkDrop>, IDeepCloneable<SocialLinkDrop>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SocialLinkDrop <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<SocialLinkDrop> _parser; //Field offset: 0x0
	public const int DropIdFieldNumber = 1; //Field offset: 0x0
	public const int SocialRewardIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string dropId_; //Field offset: 0x18
	private uint socialRewardId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string DropId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<SocialLinkDrop> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint SocialRewardId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static SocialLinkDrop() { }

	[DebuggerNonUserCode]
	public SocialLinkDrop() { }

	[DebuggerNonUserCode]
	public SocialLinkDrop(SocialLinkDrop other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SocialLinkDrop Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SocialLinkDrop other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_DropId() { }

	public static MessageParser<SocialLinkDrop> get_Parser() { }

	public uint get_SocialRewardId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SocialLinkDrop other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DropId(string value) { }

	public void set_SocialRewardId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

