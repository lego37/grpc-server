namespace GamePb;

public sealed class JoinMatchmakingQueueAsParty : IMessage<JoinMatchmakingQueueAsParty>, IMessage, IEquatable<JoinMatchmakingQueueAsParty>, IDeepCloneable<JoinMatchmakingQueueAsParty>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JoinMatchmakingQueueAsParty <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<JoinMatchmakingQueueAsParty> _parser; //Field offset: 0x0
	public const int PartyLeaderFieldNumber = 2; //Field offset: 0x0
	public const int GameModeFieldNumber = 3; //Field offset: 0x0
	public const int GameConfigParametersFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle partyLeader_; //Field offset: 0x18
	private GameMode gameMode_; //Field offset: 0x20
	private GameConfigParameters gameConfigParameters_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameConfigParameters GameConfigParameters
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<JoinMatchmakingQueueAsParty> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PlayerHandle PartyLeader
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static JoinMatchmakingQueueAsParty() { }

	[DebuggerNonUserCode]
	public JoinMatchmakingQueueAsParty() { }

	[DebuggerNonUserCode]
	public JoinMatchmakingQueueAsParty(JoinMatchmakingQueueAsParty other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JoinMatchmakingQueueAsParty Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JoinMatchmakingQueueAsParty other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConfigParameters get_GameConfigParameters() { }

	public GameMode get_GameMode() { }

	public static MessageParser<JoinMatchmakingQueueAsParty> get_Parser() { }

	public PlayerHandle get_PartyLeader() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JoinMatchmakingQueueAsParty other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConfigParameters(GameConfigParameters value) { }

	public void set_GameMode(GameMode value) { }

	public void set_PartyLeader(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

