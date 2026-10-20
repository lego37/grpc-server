namespace GamePb;

public sealed class ModifierConfig : IMessage<ModifierConfig>, IMessage, IEquatable<ModifierConfig>, IDeepCloneable<ModifierConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ModifierConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ModifierConfig> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int ModifiersFieldNumber = 2; //Field offset: 0x0
	public const int ApplyLabelsFieldNumber = 3; //Field offset: 0x0
	public const int RemoveLabelsFieldNumber = 4; //Field offset: 0x0
	public const int PresentationLabelFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<EntityAttributeModifier> _repeated_modifiers_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_applyLabels_codec; //Field offset: 0x10
	private static readonly FieldCodec<UInt32> _repeated_removeLabels_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint key_; //Field offset: 0x18
	private readonly RepeatedField<EntityAttributeModifier> modifiers_; //Field offset: 0x20
	private readonly RepeatedField<UInt32> applyLabels_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> removeLabels_; //Field offset: 0x30
	private uint presentationLabel_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> ApplyLabels
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint Key
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<EntityAttributeModifier> Modifiers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ModifierConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PresentationLabel
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> RemoveLabels
	{
		 get { } //Length: 5
	}

	private static ModifierConfig() { }

	[DebuggerNonUserCode]
	public ModifierConfig() { }

	[DebuggerNonUserCode]
	public ModifierConfig(ModifierConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ModifierConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ModifierConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_ApplyLabels() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Key() { }

	public RepeatedField<EntityAttributeModifier> get_Modifiers() { }

	public static MessageParser<ModifierConfig> get_Parser() { }

	public uint get_PresentationLabel() { }

	public RepeatedField<UInt32> get_RemoveLabels() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ModifierConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(uint value) { }

	public void set_PresentationLabel(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

