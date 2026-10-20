namespace Google.Protobuf;

public class MessageParser
{
	private Func<IMessage> factory; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <DiscardUnknownFields>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ExtensionRegistry <Extensions>k__BackingField; //Field offset: 0x20

	internal bool DiscardUnknownFields
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal ExtensionRegistry Extensions
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal MessageParser(Func<IMessage> factory, bool discardUnknownFields, ExtensionRegistry extensions) { }

	internal IMessage CreateTemplate() { }

	[CompilerGenerated]
	internal bool get_DiscardUnknownFields() { }

	[CompilerGenerated]
	internal ExtensionRegistry get_Extensions() { }

	internal void MergeFrom(IMessage message, CodedInputStream codedInput) { }

	public IMessage ParseDelimitedFrom(Stream input) { }

	public IMessage ParseFrom(Byte[] data) { }

	public IMessage ParseFrom(Byte[] data, int offset, int length) { }

	public IMessage ParseFrom(ByteString data) { }

	public IMessage ParseFrom(Stream input) { }

	public IMessage ParseFrom(ReadOnlySequence<Byte> data) { }

	public IMessage ParseFrom(CodedInputStream input) { }

	public IMessage ParseJson(string json) { }

	public MessageParser WithDiscardUnknownFields(bool discardUnknownFields) { }

	public MessageParser WithExtensionRegistry(ExtensionRegistry registry) { }

}

