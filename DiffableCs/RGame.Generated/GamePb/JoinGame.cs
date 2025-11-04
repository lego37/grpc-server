namespace GamePb;

public sealed class JoinGame : IMessage<JoinGame>, IMessage, IEquatable<JoinGame>, IDeepCloneable<JoinGame>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JoinGame <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<JoinGame> _parser; //Field offset: 0x0
	public const int GameHandleFieldNumber = 1; //Field offset: 0x0
	public const int SpectatorFieldNumber = 2; //Field offset: 0x0
	public const int CurrentGameFrameFieldNumber = 3; //Field offset: 0x0
	public const int ReconnectingFieldNumber = 4; //Field offset: 0x0
	public const int SpectatePlayerHandleFieldNumber = 5; //Field offset: 0x0
	public const int SpectatePlayerIsFriendFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameHandle gameHandle_; //Field offset: 0x18
	private bool spectator_; //Field offset: 0x20
	private int currentGameFrame_; //Field offset: 0x24
	private bool reconnecting_; //Field offset: 0x28
	private PlayerHandle spectatePlayerHandle_; //Field offset: 0x30
	private bool spectatePlayerIsFriend_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public int CurrentGameFrame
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
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<JoinGame> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool Reconnecting
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandle SpectatePlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool SpectatePlayerIsFriend
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool Spectator
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static JoinGame() { }

	[DebuggerNonUserCode]
	public JoinGame() { }

	[DebuggerNonUserCode]
	public JoinGame(JoinGame other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JoinGame Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JoinGame other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_CurrentGameFrame() { }

	public static MessageDescriptor get_Descriptor() { }

	public GameHandle get_GameHandle() { }

	public static MessageParser<JoinGame> get_Parser() { }

	public bool get_Reconnecting() { }

	public PlayerHandle get_SpectatePlayerHandle() { }

	public bool get_SpectatePlayerIsFriend() { }

	public bool get_Spectator() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JoinGame other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CurrentGameFrame(int value) { }

	public void set_GameHandle(GameHandle value) { }

	public void set_Reconnecting(bool value) { }

	public void set_SpectatePlayerHandle(PlayerHandle value) { }

	public void set_SpectatePlayerIsFriend(bool value) { }

	public void set_Spectator(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

