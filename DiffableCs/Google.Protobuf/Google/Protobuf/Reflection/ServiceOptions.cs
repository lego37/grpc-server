namespace Google.Protobuf.Reflection;

public sealed class ServiceOptions : IExtendableMessage<ServiceOptions>, IMessage<ServiceOptions>, IMessage, IEquatable<ServiceOptions>, IDeepCloneable<ServiceOptions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServiceOptions <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ServiceOptions> _parser; //Field offset: 0x0
	public const int DeprecatedFieldNumber = 33; //Field offset: 0x0
	public const int UninterpretedOptionFieldNumber = 999; //Field offset: 0x0
	private static readonly bool DeprecatedDefaultValue; //Field offset: 0x8
	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<ServiceOptions> _extensions; //Field offset: 0x18
	private int _hasBits0; //Field offset: 0x20
	private bool deprecated_; //Field offset: 0x24
	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_; //Field offset: 0x28

	private ExtensionSet<ServiceOptions> _Extensions
	{
		private get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool Deprecated
	{
		 get { } //Length: 106
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool HasDeprecated
	{
		 get { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServiceOptions> Parser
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

	private static ServiceOptions() { }

	[DebuggerNonUserCode]
	public ServiceOptions() { }

	[DebuggerNonUserCode]
	public ServiceOptions(ServiceOptions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDeprecated() { }

	public override void ClearExtension(Extension<ServiceOptions, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public override ServiceOptions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServiceOptions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	private ExtensionSet<ServiceOptions> get__Extensions() { }

	public bool get_Deprecated() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasDeprecated() { }

	public static MessageParser<ServiceOptions> get_Parser() { }

	public RepeatedField<UninterpretedOption> get_UninterpretedOption() { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	public override TValue GetExtension(Extension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<ServiceOptions, TValue> extension) { }

	public override bool HasExtension(Extension<ServiceOptions, TValue> extension) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServiceOptions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Deprecated(bool value) { }

	public override void SetExtension(Extension<ServiceOptions, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

