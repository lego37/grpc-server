namespace GamePb;

public sealed class ApplyStatusEffectsAbility : IMessage<ApplyStatusEffectsAbility>, IMessage, IEquatable<ApplyStatusEffectsAbility>, IDeepCloneable<ApplyStatusEffectsAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ApplyStatusEffectsAbility <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ApplyStatusEffectsAbility> _parser; //Field offset: 0x0
	public const int StatusEffectKeysFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_statusEffectKeys_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> statusEffectKeys_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ApplyStatusEffectsAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> StatusEffectKeys
	{
		 get { } //Length: 5
	}

	private static ApplyStatusEffectsAbility() { }

	[DebuggerNonUserCode]
	public ApplyStatusEffectsAbility() { }

	[DebuggerNonUserCode]
	public ApplyStatusEffectsAbility(ApplyStatusEffectsAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ApplyStatusEffectsAbility Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ApplyStatusEffectsAbility other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ApplyStatusEffectsAbility> get_Parser() { }

	public RepeatedField<UInt32> get_StatusEffectKeys() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ApplyStatusEffectsAbility other) { }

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

