namespace AccountPb;

public sealed class ClearLastGameConnectionInfoResponse : IMessage<ClearLastGameConnectionInfoResponse>, IMessage, IEquatable<ClearLastGameConnectionInfoResponse>, IDeepCloneable<ClearLastGameConnectionInfoResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClearLastGameConnectionInfoResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ClearLastGameConnectionInfoResponse> _parser; //Field offset: 0x0
	public const int ClearedFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool cleared_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public bool Cleared
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClearLastGameConnectionInfoResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClearLastGameConnectionInfoResponse() { }

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoResponse() { }

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoResponse(ClearLastGameConnectionInfoResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClearLastGameConnectionInfoResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ClearLastGameConnectionInfoResponse other) { }

	public bool get_Cleared() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ClearLastGameConnectionInfoResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClearLastGameConnectionInfoResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cleared(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

