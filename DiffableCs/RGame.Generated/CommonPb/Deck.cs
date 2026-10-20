namespace CommonPb;

public sealed class Deck : IMessage<Deck>, IMessage, IEquatable<Deck>, IDeepCloneable<Deck>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Deck <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<Deck> _parser; //Field offset: 0x0
	public const int UnitsFieldNumber = 1; //Field offset: 0x0
	public const int ActiveAbilityGroupsFieldNumber = 2; //Field offset: 0x0
	public const int EntitlementsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_units_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_activeAbilityGroups_codec; //Field offset: 0x10
	private static readonly FieldCodec<Entitlement> _repeated_entitlements_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> units_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> activeAbilityGroups_; //Field offset: 0x20
	private readonly RepeatedField<Entitlement> entitlements_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ActiveAbilityGroups
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<Entitlement> Entitlements
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<Deck> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> Units
	{
		 get { } //Length: 5
	}

	private static Deck() { }

	[DebuggerNonUserCode]
	public Deck() { }

	[DebuggerNonUserCode]
	public Deck(Deck other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Deck Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Deck other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ActiveAbilityGroups() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<Entitlement> get_Entitlements() { }

	public static MessageParser<Deck> get_Parser() { }

	public RepeatedField<UInt32> get_Units() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Deck other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

