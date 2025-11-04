namespace GamePb;

public sealed class GamelModeInformation : IMessage<GamelModeInformation>, IMessage, IEquatable<GamelModeInformation>, IDeepCloneable<GamelModeInformation>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GamelModeInformation <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<GamelModeInformation> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 1; //Field offset: 0x0
	public const int GlobalConfigFieldNumber = 2; //Field offset: 0x0
	public const int MapConfigFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode gameMode_; //Field offset: 0x18
	private GlobalConfig globalConfig_; //Field offset: 0x20
	private MapConfig mapConfig_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GlobalConfig GlobalConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MapConfig MapConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GamelModeInformation> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GamelModeInformation() { }

	[DebuggerNonUserCode]
	public GamelModeInformation() { }

	[DebuggerNonUserCode]
	public GamelModeInformation(GamelModeInformation other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GamelModeInformation Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GamelModeInformation other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public GlobalConfig get_GlobalConfig() { }

	public MapConfig get_MapConfig() { }

	public static MessageParser<GamelModeInformation> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GamelModeInformation other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameMode(GameMode value) { }

	public void set_GlobalConfig(GlobalConfig value) { }

	public void set_MapConfig(MapConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

