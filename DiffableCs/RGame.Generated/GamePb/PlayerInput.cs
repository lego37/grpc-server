namespace GamePb;

public sealed class PlayerInput : IMessage<PlayerInput>, IMessage, IEquatable<PlayerInput>, IDeepCloneable<PlayerInput>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerInput <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<PlayerInput> _parser; //Field offset: 0x0
	public const int ActionsFieldNumber = 1; //Field offset: 0x0
	public const int DebugClientFrameMarkerFieldNumber = 2; //Field offset: 0x0
	public const int DebugClientGameFrameFieldNumber = 3; //Field offset: 0x0
	public const int DebugSystemChecksumsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<InputAction> _repeated_actions_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt64> _repeated_debugSystemChecksums_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<InputAction> actions_; //Field offset: 0x18
	private int debugClientFrameMarker_; //Field offset: 0x20
	private int debugClientGameFrame_; //Field offset: 0x24
	private readonly RepeatedField<UInt64> debugSystemChecksums_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public RepeatedField<InputAction> Actions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public int DebugClientFrameMarker
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int DebugClientGameFrame
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt64> DebugSystemChecksums
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerInput> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static PlayerInput() { }

	[DebuggerNonUserCode]
	public PlayerInput() { }

	[DebuggerNonUserCode]
	public PlayerInput(PlayerInput other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerInput Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerInput other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<InputAction> get_Actions() { }

	public int get_DebugClientFrameMarker() { }

	public int get_DebugClientGameFrame() { }

	public RepeatedField<UInt64> get_DebugSystemChecksums() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerInput> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerInput other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DebugClientFrameMarker(int value) { }

	public void set_DebugClientGameFrame(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

