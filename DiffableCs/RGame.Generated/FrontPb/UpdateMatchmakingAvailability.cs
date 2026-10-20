namespace FrontPb;

public sealed class UpdateMatchmakingAvailability : IMessage<UpdateMatchmakingAvailability>, IMessage, IEquatable<UpdateMatchmakingAvailability>, IDeepCloneable<UpdateMatchmakingAvailability>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateMatchmakingAvailability <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<UpdateMatchmakingAvailability> _parser; //Field offset: 0x0
	public const int AvailableFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool available_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public bool Available
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpdateMatchmakingAvailability> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static UpdateMatchmakingAvailability() { }

	[DebuggerNonUserCode]
	public UpdateMatchmakingAvailability() { }

	[DebuggerNonUserCode]
	public UpdateMatchmakingAvailability(UpdateMatchmakingAvailability other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpdateMatchmakingAvailability Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(UpdateMatchmakingAvailability other) { }

	public bool get_Available() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpdateMatchmakingAvailability> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpdateMatchmakingAvailability other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Available(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

