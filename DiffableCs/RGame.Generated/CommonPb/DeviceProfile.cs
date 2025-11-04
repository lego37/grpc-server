namespace CommonPb;

public sealed class DeviceProfile : IMessage<DeviceProfile>, IMessage, IEquatable<DeviceProfile>, IDeepCloneable<DeviceProfile>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DeviceProfile <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DeviceProfile> _parser; //Field offset: 0x0
	public const int DeviceIdFieldNumber = 1; //Field offset: 0x0
	public const int DeviceModelFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string deviceId_; //Field offset: 0x18
	private string deviceModel_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string DeviceId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string DeviceModel
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<DeviceProfile> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DeviceProfile() { }

	[DebuggerNonUserCode]
	public DeviceProfile() { }

	[DebuggerNonUserCode]
	public DeviceProfile(DeviceProfile other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DeviceProfile Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DeviceProfile other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_DeviceId() { }

	public string get_DeviceModel() { }

	public static MessageParser<DeviceProfile> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DeviceProfile other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DeviceId(string value) { }

	public void set_DeviceModel(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

