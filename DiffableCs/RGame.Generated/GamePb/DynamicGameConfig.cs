namespace GamePb;

public sealed class DynamicGameConfig : IMessage<DynamicGameConfig>, IMessage, IEquatable<DynamicGameConfig>, IDeepCloneable<DynamicGameConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DynamicGameConfig <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DynamicGameConfig> _parser; //Field offset: 0x0
	public const int ArmyConfigOverridesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<DynamicArmyConfig> _repeated_armyConfigOverrides_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<DynamicArmyConfig> armyConfigOverrides_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public RepeatedField<DynamicArmyConfig> ArmyConfigOverrides
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DynamicGameConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DynamicGameConfig() { }

	[DebuggerNonUserCode]
	public DynamicGameConfig() { }

	[DebuggerNonUserCode]
	public DynamicGameConfig(DynamicGameConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DynamicGameConfig Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DynamicGameConfig other) { }

	public RepeatedField<DynamicArmyConfig> get_ArmyConfigOverrides() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DynamicGameConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DynamicGameConfig other) { }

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

