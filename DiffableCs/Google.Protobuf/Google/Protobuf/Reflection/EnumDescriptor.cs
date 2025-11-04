namespace Google.Protobuf.Reflection;

public sealed class EnumDescriptor : DescriptorBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public FileDescriptor file; //Field offset: 0x10
		public EnumDescriptor <>4__this; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal EnumValueDescriptor <.ctor>b__0(EnumValueDescriptorProto value, int i) { }

	}

	private readonly EnumDescriptorProto proto; //Field offset: 0x28
	private readonly MessageDescriptor containingType; //Field offset: 0x30
	private readonly IList<EnumValueDescriptor> values; //Field offset: 0x38
	private readonly Type clrType; //Field offset: 0x40

	public Type ClrType
	{
		 get { } //Length: 5
	}

	public MessageDescriptor ContainingType
	{
		 get { } //Length: 5
	}

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions
	{
		 get { } //Length: 207
	}

	public virtual string Name
	{
		 get { } //Length: 110
	}

	internal EnumDescriptorProto Proto
	{
		internal get { } //Length: 5
	}

	public IList<EnumValueDescriptor> Values
	{
		 get { } //Length: 5
	}

	internal EnumDescriptor(EnumDescriptorProto proto, FileDescriptor file, MessageDescriptor parent, int index, Type clrType) { }

	public EnumValueDescriptor FindValueByName(string name) { }

	public EnumValueDescriptor FindValueByNumber(int number) { }

	public Type get_ClrType() { }

	public MessageDescriptor get_ContainingType() { }

	public CustomOptions get_CustomOptions() { }

	public virtual string get_Name() { }

	internal EnumDescriptorProto get_Proto() { }

	public IList<EnumValueDescriptor> get_Values() { }

	internal virtual IReadOnlyList<DescriptorBase> GetNestedDescriptorListForField(int fieldNumber) { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption(Extension<EnumOptions, T> extension) { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption(RepeatedExtension<EnumOptions, T> extension) { }

	public EnumOptions GetOptions() { }

}

