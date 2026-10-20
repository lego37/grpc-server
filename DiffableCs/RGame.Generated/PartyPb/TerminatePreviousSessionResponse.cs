namespace PartyPb;

public sealed class TerminatePreviousSessionResponse : IMessage<TerminatePreviousSessionResponse>, IMessage, IEquatable<TerminatePreviousSessionResponse>, IDeepCloneable<TerminatePreviousSessionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TerminatePreviousSessionResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<TerminatePreviousSessionResponse> _parser; //Field offset: 0x0
	public const int ExistingSessionKickedFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool existingSessionKicked_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool ExistingSessionKicked
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<TerminatePreviousSessionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static TerminatePreviousSessionResponse() { }

	[DebuggerNonUserCode]
	public TerminatePreviousSessionResponse() { }

	[DebuggerNonUserCode]
	public TerminatePreviousSessionResponse(TerminatePreviousSessionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TerminatePreviousSessionResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(TerminatePreviousSessionResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_ExistingSessionKicked() { }

	public static MessageParser<TerminatePreviousSessionResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TerminatePreviousSessionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExistingSessionKicked(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

