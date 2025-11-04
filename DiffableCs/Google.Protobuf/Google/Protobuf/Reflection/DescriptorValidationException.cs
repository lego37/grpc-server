namespace Google.Protobuf.Reflection;

public sealed class DescriptorValidationException : Exception
{
	private readonly string name; //Field offset: 0x90
	private readonly string description; //Field offset: 0x98

	public string Description
	{
		 get { } //Length: 8
	}

	public string ProblemSymbolName
	{
		 get { } //Length: 8
	}

	internal DescriptorValidationException(IDescriptor problemDescriptor, string description) { }

	internal DescriptorValidationException(IDescriptor problemDescriptor, string description, Exception cause) { }

	public string get_Description() { }

	public string get_ProblemSymbolName() { }

}

