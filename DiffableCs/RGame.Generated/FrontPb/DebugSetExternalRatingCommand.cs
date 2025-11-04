namespace FrontPb;

public sealed class DebugSetExternalRatingCommand : IMessage<DebugSetExternalRatingCommand>, IMessage, IEquatable<DebugSetExternalRatingCommand>, IDeepCloneable<DebugSetExternalRatingCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugSetExternalRatingCommand <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DebugSetExternalRatingCommand> _parser; //Field offset: 0x0
	public const int ExternalRatingFieldNumber = 1; //Field offset: 0x0
	public const int GameModeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int externalRating_; //Field offset: 0x18
	private GameMode gameMode_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugSetExternalRatingCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugSetExternalRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugSetExternalRatingCommand() { }

	[DebuggerNonUserCode]
	public DebugSetExternalRatingCommand(DebugSetExternalRatingCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugSetExternalRatingCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugSetExternalRatingCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalRating() { }

	public GameMode get_GameMode() { }

	public static MessageParser<DebugSetExternalRatingCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugSetExternalRatingCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalRating(int value) { }

	public void set_GameMode(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

