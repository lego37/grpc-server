namespace Google.Protobuf.Reflection;

public sealed class MethodDescriptor : DescriptorBase
{
	private readonly MethodDescriptorProto proto; //Field offset: 0x28
	private readonly ServiceDescriptor service; //Field offset: 0x30
	private MessageDescriptor inputType; //Field offset: 0x38
	private MessageDescriptor outputType; //Field offset: 0x40

	[Obsolete("CustomOptions are obsolete. Use the GetOptions() method.")]
	public CustomOptions CustomOptions
	{
		 get { } //Length: 207
	}

	public MessageDescriptor InputType
	{
		 get { } //Length: 5
	}

	public bool IsClientStreaming
	{
		 get { } //Length: 29
	}

	public bool IsServerStreaming
	{
		 get { } //Length: 29
	}

	public virtual string Name
	{
		 get { } //Length: 110
	}

	public MessageDescriptor OutputType
	{
		 get { } //Length: 5
	}

	internal MethodDescriptorProto Proto
	{
		internal get { } //Length: 5
	}

	public ServiceDescriptor Service
	{
		 get { } //Length: 5
	}

	internal MethodDescriptor(MethodDescriptorProto proto, FileDescriptor file, ServiceDescriptor parent, int index) { }

	internal void CrossLink() { }

	public CustomOptions get_CustomOptions() { }

	public MessageDescriptor get_InputType() { }

	public bool get_IsClientStreaming() { }

	public bool get_IsServerStreaming() { }

	public virtual string get_Name() { }

	public MessageDescriptor get_OutputType() { }

	internal MethodDescriptorProto get_Proto() { }

	public ServiceDescriptor get_Service() { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public T GetOption(Extension<MethodOptions, T> extension) { }

	[Obsolete("GetOption is obsolete. Use the GetOptions() method.")]
	public RepeatedField<T> GetOption(RepeatedExtension<MethodOptions, T> extension) { }

	public MethodOptions GetOptions() { }

}

