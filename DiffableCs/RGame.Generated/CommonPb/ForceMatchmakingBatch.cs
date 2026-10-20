namespace CommonPb;

public sealed class ForceMatchmakingBatch : IMessage<ForceMatchmakingBatch>, IMessage, IEquatable<ForceMatchmakingBatch>, IDeepCloneable<ForceMatchmakingBatch>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ForceMatchmakingBatch <.cctor>b__22_0() { }

	}

	private static readonly MessageParser<ForceMatchmakingBatch> _parser; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ForceMatchmakingBatch> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ForceMatchmakingBatch() { }

	[DebuggerNonUserCode]
	public ForceMatchmakingBatch() { }

	[DebuggerNonUserCode]
	public ForceMatchmakingBatch(ForceMatchmakingBatch other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ForceMatchmakingBatch Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ForceMatchmakingBatch other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ForceMatchmakingBatch> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ForceMatchmakingBatch other) { }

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

