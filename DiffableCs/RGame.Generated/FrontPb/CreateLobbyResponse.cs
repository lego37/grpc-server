namespace FrontPb;

public sealed class CreateLobbyResponse : IMessage<CreateLobbyResponse>, IMessage, IEquatable<CreateLobbyResponse>, IDeepCloneable<CreateLobbyResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateLobbyResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<CreateLobbyResponse> _parser; //Field offset: 0x0
	public const int LobbyStateFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LobbyStateNotification lobbyState_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public LobbyStateNotification LobbyState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<CreateLobbyResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static CreateLobbyResponse() { }

	[DebuggerNonUserCode]
	public CreateLobbyResponse() { }

	[DebuggerNonUserCode]
	public CreateLobbyResponse(CreateLobbyResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateLobbyResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateLobbyResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public LobbyStateNotification get_LobbyState() { }

	public static MessageParser<CreateLobbyResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateLobbyResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_LobbyState(LobbyStateNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

