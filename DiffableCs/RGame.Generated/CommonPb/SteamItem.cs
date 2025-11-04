namespace CommonPb;

public sealed class SteamItem : IMessage<SteamItem>, IMessage, IEquatable<SteamItem>, IDeepCloneable<SteamItem>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamItem <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<SteamItem> _parser; //Field offset: 0x0
	public const int ItemIdFieldNumber = 1; //Field offset: 0x0
	public const int OriginalItemIdFieldNumber = 2; //Field offset: 0x0
	public const int ItemDefIdFieldNumber = 3; //Field offset: 0x0
	public const int QuantityFieldNumber = 4; //Field offset: 0x0
	public const int AcquiredFieldNumber = 5; //Field offset: 0x0
	public const int StateChangedTimestampFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong itemId_; //Field offset: 0x18
	private ulong originalItemId_; //Field offset: 0x20
	private ulong itemDefId_; //Field offset: 0x28
	private ulong quantity_; //Field offset: 0x30
	private ulong acquired_; //Field offset: 0x38
	private ulong stateChangedTimestamp_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public ulong Acquired
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong ItemDefId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong ItemId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong OriginalItemId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamItem> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong Quantity
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ulong StateChangedTimestamp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SteamItem() { }

	[DebuggerNonUserCode]
	public SteamItem() { }

	[DebuggerNonUserCode]
	public SteamItem(SteamItem other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamItem Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamItem other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ulong get_Acquired() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_ItemDefId() { }

	public ulong get_ItemId() { }

	public ulong get_OriginalItemId() { }

	public static MessageParser<SteamItem> get_Parser() { }

	public ulong get_Quantity() { }

	public ulong get_StateChangedTimestamp() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamItem other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Acquired(ulong value) { }

	public void set_ItemDefId(ulong value) { }

	public void set_ItemId(ulong value) { }

	public void set_OriginalItemId(ulong value) { }

	public void set_Quantity(ulong value) { }

	public void set_StateChangedTimestamp(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

