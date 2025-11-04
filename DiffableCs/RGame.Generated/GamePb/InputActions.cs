namespace GamePb;

public sealed class InputActions : IMessage<InputActions>, IMessage, IEquatable<InputActions>, IDeepCloneable<InputActions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InputActions <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<InputActions> _parser; //Field offset: 0x0
	public const int PlayerInputActionsFieldNumber = 6; //Field offset: 0x0
	public const int DebugSystemChecksumMismatchesFieldNumber = 5; //Field offset: 0x0
	public const int SpectatorCountFieldNumber = 7; //Field offset: 0x0
	public const int DebugGameTimeStepMsFieldNumber = 3; //Field offset: 0x0
	public const int DebugGameSpeedFieldNumber = 4; //Field offset: 0x0
	public const int DebugFramesPerSecondFieldNumber = 2; //Field offset: 0x0
	public const int GameFrameFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<Boolean> _repeated_debugSystemChecksumMismatches_codec; //Field offset: 0x8
	private static readonly FieldCodec<InputActionsByPlayer> _repeated_playerInputActions_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int gameFrame_; //Field offset: 0x18
	private int debugFramesPerSecond_; //Field offset: 0x1C
	private int debugGameTimeStepMs_; //Field offset: 0x20
	private float debugGameSpeed_; //Field offset: 0x24
	private readonly RepeatedField<Boolean> debugSystemChecksumMismatches_; //Field offset: 0x28
	private readonly RepeatedField<InputActionsByPlayer> playerInputActions_; //Field offset: 0x30
	private int spectatorCount_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public int DebugFramesPerSecond
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public float DebugGameSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public int DebugGameTimeStepMs
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<Boolean> DebugSystemChecksumMismatches
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int GameFrame
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<InputActions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<InputActionsByPlayer> PlayerInputActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public int SpectatorCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static InputActions() { }

	[DebuggerNonUserCode]
	public InputActions() { }

	[DebuggerNonUserCode]
	public InputActions(InputActions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InputActions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InputActions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_DebugFramesPerSecond() { }

	public float get_DebugGameSpeed() { }

	public int get_DebugGameTimeStepMs() { }

	public RepeatedField<Boolean> get_DebugSystemChecksumMismatches() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_GameFrame() { }

	public static MessageParser<InputActions> get_Parser() { }

	public RepeatedField<InputActionsByPlayer> get_PlayerInputActions() { }

	public int get_SpectatorCount() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InputActions other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DebugFramesPerSecond(int value) { }

	public void set_DebugGameSpeed(float value) { }

	public void set_DebugGameTimeStepMs(int value) { }

	public void set_GameFrame(int value) { }

	public void set_SpectatorCount(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

