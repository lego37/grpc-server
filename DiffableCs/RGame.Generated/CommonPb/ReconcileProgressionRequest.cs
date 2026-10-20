namespace CommonPb;

public sealed class ReconcileProgressionRequest : IMessage<ReconcileProgressionRequest>, IMessage, IEquatable<ReconcileProgressionRequest>, IDeepCloneable<ReconcileProgressionRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ReconcileProgressionRequest <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<ReconcileProgressionRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 2; //Field offset: 0x0
	public const int RegionFieldNumber = 3; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ServiceHandle frontHandle_; //Field offset: 0x20
	private Region region_; //Field offset: 0x28
	private BICommonFields biCommonFields_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ReconcileProgressionRequest> Parser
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

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ReconcileProgressionRequest() { }

	[DebuggerNonUserCode]
	public ReconcileProgressionRequest() { }

	[DebuggerNonUserCode]
	public ReconcileProgressionRequest(ReconcileProgressionRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ReconcileProgressionRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ReconcileProgressionRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BICommonFields get_BiCommonFields() { }

	public static MessageDescriptor get_Descriptor() { }

	public ServiceHandle get_FrontHandle() { }

	public static MessageParser<ReconcileProgressionRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public Region get_Region() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ReconcileProgressionRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Region(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

