namespace GamePb;

public sealed class Replay : IMessage<Replay>, IMessage, IEquatable<Replay>, IDeepCloneable<Replay>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Replay <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<Replay> _parser; //Field offset: 0x0
	public const int GameDataFieldNumber = 1; //Field offset: 0x0
	public const int InputActionsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<InputActions> _repeated_inputActions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameData gameData_; //Field offset: 0x18
	private readonly RepeatedField<InputActions> inputActions_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameData GameData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<InputActions> InputActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<Replay> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static Replay() { }

	[DebuggerNonUserCode]
	public Replay() { }

	[DebuggerNonUserCode]
	public Replay(Replay other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Replay Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Replay other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameData get_GameData() { }

	public RepeatedField<InputActions> get_InputActions() { }

	public static MessageParser<Replay> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Replay other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameData(GameData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

