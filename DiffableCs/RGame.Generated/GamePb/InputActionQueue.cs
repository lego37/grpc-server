namespace GamePb;

public sealed class InputActionQueue : IMessage<InputActionQueue>, IMessage, IEquatable<InputActionQueue>, IDeepCloneable<InputActionQueue>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InputActionQueue <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<InputActionQueue> _parser; //Field offset: 0x0
	public const int ActionsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<InputAction> _repeated_actions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<InputAction> actions_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public RepeatedField<InputAction> Actions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<InputActionQueue> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static InputActionQueue() { }

	[DebuggerNonUserCode]
	public InputActionQueue() { }

	[DebuggerNonUserCode]
	public InputActionQueue(InputActionQueue other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InputActionQueue Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(InputActionQueue other) { }

	public RepeatedField<InputAction> get_Actions() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<InputActionQueue> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InputActionQueue other) { }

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

