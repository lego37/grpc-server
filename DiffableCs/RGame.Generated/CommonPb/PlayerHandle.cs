namespace CommonPb;

public sealed class PlayerHandle : IMessage<PlayerHandle>, IMessage, IEquatable<PlayerHandle>, IDeepCloneable<PlayerHandle>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerHandle <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerHandle> _parser; //Field offset: 0x0
	public const int SteamIdFieldNumber = 1; //Field offset: 0x0
	public const int IsAliasedFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong steamId_; //Field offset: 0x18
	private bool isAliased_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool IsAliased
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerHandle> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong SteamId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static PlayerHandle() { }

	[DebuggerNonUserCode]
	public PlayerHandle() { }

	[DebuggerNonUserCode]
	public PlayerHandle(PlayerHandle other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerHandle Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerHandle other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_IsAliased() { }

	public static MessageParser<PlayerHandle> get_Parser() { }

	public ulong get_SteamId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerHandle other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IsAliased(bool value) { }

	public void set_SteamId(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

