namespace AccountPb;

public sealed class GetEndOfGameProgressionDependenciesRequest : IMessage<GetEndOfGameProgressionDependenciesRequest>, IMessage, IEquatable<GetEndOfGameProgressionDependenciesRequest>, IDeepCloneable<GetEndOfGameProgressionDependenciesRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetEndOfGameProgressionDependenciesRequest <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GetEndOfGameProgressionDependenciesRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetEndOfGameProgressionDependenciesRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GetEndOfGameProgressionDependenciesRequest() { }

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesRequest() { }

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesRequest(GetEndOfGameProgressionDependenciesRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetEndOfGameProgressionDependenciesRequest Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetEndOfGameProgressionDependenciesRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GetEndOfGameProgressionDependenciesRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetEndOfGameProgressionDependenciesRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

