namespace CommonPb;

public sealed class ClientStatTracker : IMessage<ClientStatTracker>, IMessage, IEquatable<ClientStatTracker>, IDeepCloneable<ClientStatTracker>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientStatTracker <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ClientStatTracker> _parser; //Field offset: 0x0
	public const int AvgRttMsFieldNumber = 1; //Field offset: 0x0
	public const int AvgFpsFieldNumber = 2; //Field offset: 0x0
	public const int UiActionsFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint avgRttMs_; //Field offset: 0x18
	private uint avgFps_; //Field offset: 0x1C
	private AnalyticsUIActions uiActions_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint AvgFps
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint AvgRttMs
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientStatTracker> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public AnalyticsUIActions UiActions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ClientStatTracker() { }

	[DebuggerNonUserCode]
	public ClientStatTracker() { }

	[DebuggerNonUserCode]
	public ClientStatTracker(ClientStatTracker other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientStatTracker Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientStatTracker other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AvgFps() { }

	public uint get_AvgRttMs() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ClientStatTracker> get_Parser() { }

	public AnalyticsUIActions get_UiActions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientStatTracker other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AvgFps(uint value) { }

	public void set_AvgRttMs(uint value) { }

	public void set_UiActions(AnalyticsUIActions value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

