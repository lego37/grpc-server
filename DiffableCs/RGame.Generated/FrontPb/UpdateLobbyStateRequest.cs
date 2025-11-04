namespace FrontPb;

public sealed class UpdateLobbyStateRequest : IMessage<UpdateLobbyStateRequest>, IMessage, IEquatable<UpdateLobbyStateRequest>, IDeepCloneable<UpdateLobbyStateRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateLobbyStateRequest <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<UpdateLobbyStateRequest> _parser; //Field offset: 0x0
	public const int UpdateActionsFieldNumber = 1; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<LobbyStateUpdateAction> _repeated_updateActions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<LobbyStateUpdateAction> updateActions_; //Field offset: 0x18
	private PlayerHandleWithName playerHandle_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpdateLobbyStateRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<LobbyStateUpdateAction> UpdateActions
	{
		 get { } //Length: 5
	}

	private static UpdateLobbyStateRequest() { }

	[DebuggerNonUserCode]
	public UpdateLobbyStateRequest() { }

	[DebuggerNonUserCode]
	public UpdateLobbyStateRequest(UpdateLobbyStateRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpdateLobbyStateRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpdateLobbyStateRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpdateLobbyStateRequest> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public RepeatedField<LobbyStateUpdateAction> get_UpdateActions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpdateLobbyStateRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

