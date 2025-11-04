namespace AccountPb;

public sealed class UpdateLastGameConnectionInfoRequest : IMessage<UpdateLastGameConnectionInfoRequest>, IMessage, IEquatable<UpdateLastGameConnectionInfoRequest>, IDeepCloneable<UpdateLastGameConnectionInfoRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateLastGameConnectionInfoRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<UpdateLastGameConnectionInfoRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int GameConnectionInfoFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private GameConnectionInfo gameConnectionInfo_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameConnectionInfo GameConnectionInfo
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpdateLastGameConnectionInfoRequest> Parser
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

	private static UpdateLastGameConnectionInfoRequest() { }

	[DebuggerNonUserCode]
	public UpdateLastGameConnectionInfoRequest() { }

	[DebuggerNonUserCode]
	public UpdateLastGameConnectionInfoRequest(UpdateLastGameConnectionInfoRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpdateLastGameConnectionInfoRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpdateLastGameConnectionInfoRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConnectionInfo get_GameConnectionInfo() { }

	public static MessageParser<UpdateLastGameConnectionInfoRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpdateLastGameConnectionInfoRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConnectionInfo(GameConnectionInfo value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

