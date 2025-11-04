namespace GamePb;

public sealed class JoinArmyAction : IMessage<JoinArmyAction>, IMessage, IEquatable<JoinArmyAction>, IDeepCloneable<JoinArmyAction>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JoinArmyAction <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<JoinArmyAction> _parser; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 1; //Field offset: 0x0
	public const int DeckFieldNumber = 2; //Field offset: 0x0
	public const int BannerIdFieldNumber = 3; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint armyId_; //Field offset: 0x18
	private Deck deck_; //Field offset: 0x20
	private uint bannerId_; //Field offset: 0x28
	private uint portraitId_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	public uint ArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Deck Deck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<JoinArmyAction> Parser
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

	private static JoinArmyAction() { }

	[DebuggerNonUserCode]
	public JoinArmyAction() { }

	[DebuggerNonUserCode]
	public JoinArmyAction(JoinArmyAction other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JoinArmyAction Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JoinArmyAction other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_ArmyId() { }

	public uint get_BannerId() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<JoinArmyAction> get_Parser() { }

	public uint get_PortraitId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JoinArmyAction other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyId(uint value) { }

	public void set_BannerId(uint value) { }

	public void set_Deck(Deck value) { }

	public void set_PortraitId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

