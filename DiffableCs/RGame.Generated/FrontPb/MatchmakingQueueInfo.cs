namespace FrontPb;

public sealed class MatchmakingQueueInfo : IMessage<MatchmakingQueueInfo>, IMessage, IEquatable<MatchmakingQueueInfo>, IDeepCloneable<MatchmakingQueueInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingQueueInfo <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<MatchmakingQueueInfo> _parser; //Field offset: 0x0
	public const int MapNameFieldNumber = 1; //Field offset: 0x0
	public const int AssetRuntimeKeyFieldNumber = 2; //Field offset: 0x0
	public const int QueueSizeFieldNumber = 3; //Field offset: 0x0
	public const int VersionBuildFieldNumber = 4; //Field offset: 0x0
	public const int DllProfileFieldNumber = 5; //Field offset: 0x0
	public const int RegionFieldNumber = 6; //Field offset: 0x0
	public const int GameModeFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string mapName_; //Field offset: 0x18
	private string assetRuntimeKey_; //Field offset: 0x20
	private int queueSize_; //Field offset: 0x28
	private VersionBuild versionBuild_; //Field offset: 0x30
	private DllProfile dllProfile_; //Field offset: 0x38
	private Region region_; //Field offset: 0x40
	private GameMode gameMode_; //Field offset: 0x44

	[DebuggerNonUserCode]
	public string AssetRuntimeKey
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DllProfile DllProfile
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
	public string MapName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingQueueInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public int QueueSize
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public VersionBuild VersionBuild
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static MatchmakingQueueInfo() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueInfo() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueInfo(MatchmakingQueueInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingQueueInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingQueueInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_AssetRuntimeKey() { }

	public static MessageDescriptor get_Descriptor() { }

	public DllProfile get_DllProfile() { }

	public GameMode get_GameMode() { }

	public string get_MapName() { }

	public static MessageParser<MatchmakingQueueInfo> get_Parser() { }

	public int get_QueueSize() { }

	public Region get_Region() { }

	public VersionBuild get_VersionBuild() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingQueueInfo other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AssetRuntimeKey(string value) { }

	public void set_DllProfile(DllProfile value) { }

	public void set_GameMode(GameMode value) { }

	public void set_MapName(string value) { }

	public void set_QueueSize(int value) { }

	public void set_Region(Region value) { }

	public void set_VersionBuild(VersionBuild value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

