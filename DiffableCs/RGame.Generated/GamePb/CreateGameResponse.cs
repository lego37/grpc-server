namespace GamePb;

public sealed class CreateGameResponse : IMessage<CreateGameResponse>, IMessage, IEquatable<CreateGameResponse>, IDeepCloneable<CreateGameResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateGameResponse <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<CreateGameResponse> _parser; //Field offset: 0x0
	public const int CreatedGameFieldNumber = 1; //Field offset: 0x0
	public const int GameModeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameConnectionInfo createdGame_; //Field offset: 0x18
	private GameMode gameMode_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public GameConnectionInfo CreatedGame
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<CreateGameResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static CreateGameResponse() { }

	[DebuggerNonUserCode]
	public CreateGameResponse() { }

	[DebuggerNonUserCode]
	public CreateGameResponse(CreateGameResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateGameResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateGameResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public GameConnectionInfo get_CreatedGame() { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public static MessageParser<CreateGameResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateGameResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreatedGame(GameConnectionInfo value) { }

	public void set_GameMode(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

