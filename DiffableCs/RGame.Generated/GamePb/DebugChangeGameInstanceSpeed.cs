namespace GamePb;

public sealed class DebugChangeGameInstanceSpeed : IMessage<DebugChangeGameInstanceSpeed>, IMessage, IEquatable<DebugChangeGameInstanceSpeed>, IDeepCloneable<DebugChangeGameInstanceSpeed>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugChangeGameInstanceSpeed <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DebugChangeGameInstanceSpeed> _parser; //Field offset: 0x0
	public const int FramesPerSecondFieldNumber = 1; //Field offset: 0x0
	public const int GameSpeedFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int framesPerSecond_; //Field offset: 0x18
	private float gameSpeed_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int FramesPerSecond
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public float GameSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugChangeGameInstanceSpeed> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugChangeGameInstanceSpeed() { }

	[DebuggerNonUserCode]
	public DebugChangeGameInstanceSpeed() { }

	[DebuggerNonUserCode]
	public DebugChangeGameInstanceSpeed(DebugChangeGameInstanceSpeed other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugChangeGameInstanceSpeed Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugChangeGameInstanceSpeed other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_FramesPerSecond() { }

	public float get_GameSpeed() { }

	public static MessageParser<DebugChangeGameInstanceSpeed> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugChangeGameInstanceSpeed other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FramesPerSecond(int value) { }

	public void set_GameSpeed(float value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

