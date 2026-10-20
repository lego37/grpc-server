namespace GamePb;

public sealed class StatusEffectConfig : IMessage<StatusEffectConfig>, IMessage, IEquatable<StatusEffectConfig>, IDeepCloneable<StatusEffectConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StatusEffectConfig <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<StatusEffectConfig> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int LifetimeFieldNumber = 2; //Field offset: 0x0
	public const int InterruptOnAttackFieldNumber = 3; //Field offset: 0x0
	public const int ModifierKeysFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_modifierKeys_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint key_; //Field offset: 0x18
	private long lifetime_; //Field offset: 0x20
	private bool interruptOnAttack_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> modifierKeys_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool InterruptOnAttack
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint Key
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long Lifetime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ModifierKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<StatusEffectConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static StatusEffectConfig() { }

	[DebuggerNonUserCode]
	public StatusEffectConfig() { }

	[DebuggerNonUserCode]
	public StatusEffectConfig(StatusEffectConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override StatusEffectConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(StatusEffectConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_InterruptOnAttack() { }

	public uint get_Key() { }

	public long get_Lifetime() { }

	public RepeatedField<UInt32> get_ModifierKeys() { }

	public static MessageParser<StatusEffectConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(StatusEffectConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InterruptOnAttack(bool value) { }

	public void set_Key(uint value) { }

	public void set_Lifetime(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

