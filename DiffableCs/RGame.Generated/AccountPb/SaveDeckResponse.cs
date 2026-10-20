namespace AccountPb;

public sealed class SaveDeckResponse : IMessage<SaveDeckResponse>, IMessage, IEquatable<SaveDeckResponse>, IDeepCloneable<SaveDeckResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveDeckResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SaveDeckResponse> _parser; //Field offset: 0x0
	public const int SaveSuccessfulFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool saveSuccessful_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SaveDeckResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool SaveSuccessful
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static SaveDeckResponse() { }

	[DebuggerNonUserCode]
	public SaveDeckResponse() { }

	[DebuggerNonUserCode]
	public SaveDeckResponse(SaveDeckResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveDeckResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveDeckResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveDeckResponse> get_Parser() { }

	public bool get_SaveSuccessful() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveDeckResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SaveSuccessful(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

