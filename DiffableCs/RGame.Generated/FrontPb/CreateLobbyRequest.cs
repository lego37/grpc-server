namespace FrontPb;

public sealed class CreateLobbyRequest : IMessage<CreateLobbyRequest>, IMessage, IEquatable<CreateLobbyRequest>, IDeepCloneable<CreateLobbyRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateLobbyRequest <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<CreateLobbyRequest> _parser; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 7; //Field offset: 0x0
	public const int BannerIdFieldNumber = 6; //Field offset: 0x0
	public const int GameConfigParamsFieldNumber = 5; //Field offset: 0x0
	public const int RatingFieldNumber = 8; //Field offset: 0x0
	public const int GameModeFieldNumber = 3; //Field offset: 0x0
	public const int RegionFieldNumber = 4; //Field offset: 0x0
	public const int HostFrontHandleFieldNumber = 2; //Field offset: 0x0
	public const int HostPlayerFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName hostPlayer_; //Field offset: 0x18
	private ServiceHandle hostFrontHandle_; //Field offset: 0x20
	private GameMode gameMode_; //Field offset: 0x28
	private Region region_; //Field offset: 0x2C
	private GameConfigParameters gameConfigParams_; //Field offset: 0x30
	private uint bannerId_; //Field offset: 0x38
	private uint portraitId_; //Field offset: 0x3C
	private MatchmakingRating rating_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public uint BannerId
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
	public GameConfigParameters GameConfigParams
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
	public ServiceHandle HostFrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName HostPlayer
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<CreateLobbyRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static CreateLobbyRequest() { }

	[DebuggerNonUserCode]
	public CreateLobbyRequest() { }

	[DebuggerNonUserCode]
	public CreateLobbyRequest(CreateLobbyRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateLobbyRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateLobbyRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BannerId() { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConfigParameters get_GameConfigParams() { }

	public GameMode get_GameMode() { }

	public ServiceHandle get_HostFrontHandle() { }

	public PlayerHandleWithName get_HostPlayer() { }

	public static MessageParser<CreateLobbyRequest> get_Parser() { }

	public uint get_PortraitId() { }

	public MatchmakingRating get_Rating() { }

	public Region get_Region() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateLobbyRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BannerId(uint value) { }

	public void set_GameConfigParams(GameConfigParameters value) { }

	public void set_GameMode(GameMode value) { }

	public void set_HostFrontHandle(ServiceHandle value) { }

	public void set_HostPlayer(PlayerHandleWithName value) { }

	public void set_PortraitId(uint value) { }

	public void set_Rating(MatchmakingRating value) { }

	public void set_Region(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

