namespace FrontPb;

public sealed class ClearLastGameConnectionInfoRequest : IMessage<ClearLastGameConnectionInfoRequest>, IMessage, IEquatable<ClearLastGameConnectionInfoRequest>, IDeepCloneable<ClearLastGameConnectionInfoRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClearLastGameConnectionInfoRequest <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ClearLastGameConnectionInfoRequest> _parser; //Field offset: 0x0
	public const int GameHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameHandle gameHandle_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClearLastGameConnectionInfoRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClearLastGameConnectionInfoRequest() { }

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoRequest() { }

	[DebuggerNonUserCode]
	public ClearLastGameConnectionInfoRequest(ClearLastGameConnectionInfoRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClearLastGameConnectionInfoRequest Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ClearLastGameConnectionInfoRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameHandle get_GameHandle() { }

	public static MessageParser<ClearLastGameConnectionInfoRequest> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClearLastGameConnectionInfoRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameHandle(GameHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

