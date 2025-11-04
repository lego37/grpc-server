namespace GamePb;

public sealed class InputActionsByPlayer : IMessage<InputActionsByPlayer>, IMessage, IEquatable<InputActionsByPlayer>, IDeepCloneable<InputActionsByPlayer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InputActionsByPlayer <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<InputActionsByPlayer> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ActionsFieldNumber = 2; //Field offset: 0x0
	public const int DebugClientFrameMarkersFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<InputAction> _repeated_actions_codec; //Field offset: 0x8
	private static readonly FieldCodec<Int32> _repeated_debugClientFrameMarkers_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle playerHandle_; //Field offset: 0x18
	private readonly RepeatedField<InputAction> actions_; //Field offset: 0x20
	private readonly RepeatedField<Int32> debugClientFrameMarkers_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public RepeatedField<InputAction> Actions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<Int32> DebugClientFrameMarkers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<InputActionsByPlayer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static InputActionsByPlayer() { }

	[DebuggerNonUserCode]
	public InputActionsByPlayer() { }

	[DebuggerNonUserCode]
	public InputActionsByPlayer(InputActionsByPlayer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InputActionsByPlayer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InputActionsByPlayer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<InputAction> get_Actions() { }

	public RepeatedField<Int32> get_DebugClientFrameMarkers() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<InputActionsByPlayer> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InputActionsByPlayer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

