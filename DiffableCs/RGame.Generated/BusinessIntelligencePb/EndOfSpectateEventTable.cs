namespace BusinessIntelligencePb;

public sealed class EndOfSpectateEventTable : IMessage<EndOfSpectateEventTable>, IMessage, IEquatable<EndOfSpectateEventTable>, IDeepCloneable<EndOfSpectateEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfSpectateEventTable <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<EndOfSpectateEventTable> _parser; //Field offset: 0x0
	public const int BGameEndedFieldNumber = 7; //Field offset: 0x0
	public const int SSpectateSessionIdFieldNumber = 6; //Field offset: 0x0
	public const int SGameIdFieldNumber = 5; //Field offset: 0x0
	public const int BIsDirectFriendFieldNumber = 8; //Field offset: 0x0
	public const int ISpectateDurationFieldNumber = 3; //Field offset: 0x0
	public const int NSpectatedPlayerIdFieldNumber = 4; //Field offset: 0x0
	public const int TsSpectateEndFieldNumber = 2; //Field offset: 0x0
	public const int TsSpectateStartFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long tsSpectateStart_; //Field offset: 0x18
	private long tsSpectateEnd_; //Field offset: 0x20
	private int iSpectateDuration_; //Field offset: 0x28
	private ulong nSpectatedPlayerId_; //Field offset: 0x30
	private string sGameId_; //Field offset: 0x38
	private string sSpectateSessionId_; //Field offset: 0x40
	private bool bGameEnded_; //Field offset: 0x48
	private bool bIsDirectFriend_; //Field offset: 0x49

	[DebuggerNonUserCode]
	public bool BGameEnded
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BIsDirectFriend
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ISpectateDuration
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NSpectatedPlayerId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfSpectateEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SGameId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SSpectateSessionId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public long TsSpectateEnd
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long TsSpectateStart
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static EndOfSpectateEventTable() { }

	[DebuggerNonUserCode]
	public EndOfSpectateEventTable() { }

	[DebuggerNonUserCode]
	public EndOfSpectateEventTable(EndOfSpectateEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfSpectateEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfSpectateEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_BGameEnded() { }

	public bool get_BIsDirectFriend() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ISpectateDuration() { }

	public ulong get_NSpectatedPlayerId() { }

	public static MessageParser<EndOfSpectateEventTable> get_Parser() { }

	public string get_SGameId() { }

	public string get_SSpectateSessionId() { }

	public long get_TsSpectateEnd() { }

	public long get_TsSpectateStart() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfSpectateEventTable other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BGameEnded(bool value) { }

	public void set_BIsDirectFriend(bool value) { }

	public void set_ISpectateDuration(int value) { }

	public void set_NSpectatedPlayerId(ulong value) { }

	public void set_SGameId(string value) { }

	public void set_SSpectateSessionId(string value) { }

	public void set_TsSpectateEnd(long value) { }

	public void set_TsSpectateStart(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

