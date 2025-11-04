namespace CommonPb;

public sealed class PlayerName : IMessage<PlayerName>, IMessage, IEquatable<PlayerName>, IDeepCloneable<PlayerName>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerName <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerName> _parser; //Field offset: 0x0
	public const int CategoryFieldNumber = 1; //Field offset: 0x0
	public const int NameFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerNameCategory category_; //Field offset: 0x18
	private string name_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public PlayerNameCategory Category
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerName> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static PlayerName() { }

	[DebuggerNonUserCode]
	public PlayerName() { }

	[DebuggerNonUserCode]
	public PlayerName(PlayerName other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerName Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerName other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public PlayerNameCategory get_Category() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Name() { }

	public static MessageParser<PlayerName> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerName other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Category(PlayerNameCategory value) { }

	public void set_Name(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

