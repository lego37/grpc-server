namespace Google.Protobuf.Reflection;

public sealed class EnumValueDescriptor : DescriptorBase
{
	private readonly EnumDescriptor enumDescriptor; //Field offset: 0x28
	private readonly EnumValueDescriptorProto proto; //Field offset: 0x30

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions
	{
		 get { } //Length: 207
	}

	public EnumDescriptor EnumDescriptor
	{
		 get { } //Length: 5
	}

	public virtual string Name
	{
		 get { } //Length: 110
	}

	public int Number
	{
		 get { } //Length: 29
	}

	internal EnumValueDescriptorProto Proto
	{
		internal get { } //Length: 5
	}

	internal EnumValueDescriptor(EnumValueDescriptorProto proto, FileDescriptor file, EnumDescriptor parent, int index) { }

	public CustomOptions get_CustomOptions() { }

	public EnumDescriptor get_EnumDescriptor() { }

	public virtual string get_Name() { }

	public int get_Number() { }

	internal EnumValueDescriptorProto get_Proto() { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption(Extension<EnumValueOptions, T> extension) { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption(RepeatedExtension<EnumValueOptions, T> extension) { }

	public EnumValueOptions GetOptions() { }

}

