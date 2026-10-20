namespace Google.Protobuf.Reflection;

public sealed class OneofOptions : IExtendableMessage<OneofOptions>, IMessage<OneofOptions>, IMessage, IEquatable<OneofOptions>, IDeepCloneable<OneofOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal OneofOptions <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<OneofOptions> _parser; //Field offset: 0x0
	public const int UninterpretedOptionFieldNumber = 999; //Field offset: 0x0
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<OneofOptions> _extensions; //Field offset: 0x18
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x20

	private ExtensionSet<OneofOptions> _Extensions
	{
		private get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<OneofOptions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UninterpretedOption> UninterpretedOption
	{
		 get { } //Length: 5
	}

	private static OneofOptions() { }

	[DebuggerNonUserCode]
	public OneofOptions() { }

	[DebuggerNonUserCode]
	public OneofOptions(OneofOptions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	public override void ClearExtension(Extension<OneofOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<OneofOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public override OneofOptions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(OneofOptions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	private ExtensionSet<OneofOptions> get__Extensions() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<OneofOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override TValue GetExtension(Extension<OneofOptions, TValue> extension) { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<OneofOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<OneofOptions, TValue> extension) { }

	public override bool HasExtension(Extension<OneofOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(OneofOptions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public override void SetExtension(Extension<OneofOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

