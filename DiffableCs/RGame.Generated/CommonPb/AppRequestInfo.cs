namespace CommonPb;

public sealed class AppRequestInfo : IMessage<AppRequestInfo>, IMessage, IEquatable<AppRequestInfo>, IDeepCloneable<AppRequestInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AppRequestInfo <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<AppRequestInfo> _parser; //Field offset: 0x0
	public const int AppNameFieldNumber = 1; //Field offset: 0x0
	public const int AppNamespaceFieldNumber = 2; //Field offset: 0x0
	public const int AppIpFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string appName_; //Field offset: 0x18
	private string appNamespace_; //Field offset: 0x20
	private string appIp_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public string AppIp
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string AppName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string AppNamespace
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<AppRequestInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AppRequestInfo() { }

	[DebuggerNonUserCode]
	public AppRequestInfo() { }

	[DebuggerNonUserCode]
	public AppRequestInfo(AppRequestInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AppRequestInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AppRequestInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_AppIp() { }

	public string get_AppName() { }

	public string get_AppNamespace() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<AppRequestInfo> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AppRequestInfo other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AppIp(string value) { }

	public void set_AppName(string value) { }

	public void set_AppNamespace(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

