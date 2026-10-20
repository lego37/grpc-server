namespace CommonPb;

public sealed class PlayerHandleWithName : IMessage<PlayerHandleWithName>, IMessage, IEquatable<PlayerHandleWithName>, IDeepCloneable<PlayerHandleWithName>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerHandleWithName <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<PlayerHandleWithName> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int PlayerNameFieldNumber = 2; //Field offset: 0x0
	public const int PlayerNameLocKeyIdFieldNumber = 3; //Field offset: 0x0
	public const int FilteredNameFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private string playerName_; //Field offset: 0x20
	private long playerNameLocKeyId_; //Field offset: 0x28
	private string filteredName_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string FilteredName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerHandleWithName> Parser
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

	[DebuggerNonUserCode]
	public string PlayerName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public long PlayerNameLocKeyId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static PlayerHandleWithName() { }

	[DebuggerNonUserCode]
	public PlayerHandleWithName() { }

	[DebuggerNonUserCode]
	public PlayerHandleWithName(PlayerHandleWithName other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerHandleWithName Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerHandleWithName other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_FilteredName() { }

	public static MessageParser<PlayerHandleWithName> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public string get_PlayerName() { }

	public long get_PlayerNameLocKeyId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerHandleWithName other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FilteredName(string value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_PlayerName(string value) { }

	public void set_PlayerNameLocKeyId(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

