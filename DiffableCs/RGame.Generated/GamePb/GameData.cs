namespace GamePb;

public sealed class GameData : IMessage<GameData>, IMessage, IEquatable<GameData>, IDeepCloneable<GameData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameData <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GameData> _parser; //Field offset: 0x0
	public const int GameConfigFieldNumber = 1; //Field offset: 0x0
	public const int InitialActionsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<InputAction> _repeated_initialActions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameConfig gameConfig_; //Field offset: 0x18
	private readonly RepeatedField<InputAction> initialActions_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameConfig GameConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<InputAction> InitialActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GameData() { }

	[DebuggerNonUserCode]
	public GameData() { }

	[DebuggerNonUserCode]
	public GameData(GameData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConfig get_GameConfig() { }

	public RepeatedField<InputAction> get_InitialActions() { }

	public static MessageParser<GameData> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConfig(GameConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

