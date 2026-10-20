namespace FrontPb;

public sealed class UpdateLobbyMember : IMessage<UpdateLobbyMember>, IMessage, IEquatable<UpdateLobbyMember>, IDeepCloneable<UpdateLobbyMember>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UpdateLobbyMember <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<UpdateLobbyMember> _parser; //Field offset: 0x0
	public const int PlayerToChangeFieldNumber = 1; //Field offset: 0x0
	public const int RoleFieldNumber = 2; //Field offset: 0x0
	public const int RoleSlotFieldNumber = 3; //Field offset: 0x0
	public const int SwapWithPlayerFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerToChange_; //Field offset: 0x18
	private LobbyRole role_; //Field offset: 0x20
	private int roleSlot_; //Field offset: 0x24
	private PlayerHandleWithName swapWithPlayer_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<UpdateLobbyMember> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerToChange
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LobbyRole Role
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int RoleSlot
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName SwapWithPlayer
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static UpdateLobbyMember() { }

	[DebuggerNonUserCode]
	public UpdateLobbyMember() { }

	[DebuggerNonUserCode]
	public UpdateLobbyMember(UpdateLobbyMember other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override UpdateLobbyMember Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UpdateLobbyMember other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<UpdateLobbyMember> get_Parser() { }

	public PlayerHandleWithName get_PlayerToChange() { }

	public LobbyRole get_Role() { }

	public int get_RoleSlot() { }

	public PlayerHandleWithName get_SwapWithPlayer() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UpdateLobbyMember other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerToChange(PlayerHandleWithName value) { }

	public void set_Role(LobbyRole value) { }

	public void set_RoleSlot(int value) { }

	public void set_SwapWithPlayer(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

