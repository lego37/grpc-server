namespace ExternalPb;

public sealed class SteamAddItemsRequest : IMessage<SteamAddItemsRequest>, IMessage, IEquatable<SteamAddItemsRequest>, IDeepCloneable<SteamAddItemsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamAddItemsRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SteamAddItemsRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int EntitlementsFieldNumber = 2; //Field offset: 0x0
	public const int SteamRequestIdFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private RewardItemEntitlementList entitlements_; //Field offset: 0x20
	private ulong steamRequestId_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RewardItemEntitlementList Entitlements
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamAddItemsRequest> Parser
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

	[DebuggerNonUserCode]
	public ulong SteamRequestId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SteamAddItemsRequest() { }

	[DebuggerNonUserCode]
	public SteamAddItemsRequest() { }

	[DebuggerNonUserCode]
	public SteamAddItemsRequest(SteamAddItemsRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamAddItemsRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamAddItemsRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RewardItemEntitlementList get_Entitlements() { }

	public static MessageParser<SteamAddItemsRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public ulong get_SteamRequestId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamAddItemsRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Entitlements(RewardItemEntitlementList value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_SteamRequestId(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

