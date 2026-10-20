namespace CommonPb;

public sealed class EnvironmentConfig : IMessage<EnvironmentConfig>, IMessage, IEquatable<EnvironmentConfig>, IDeepCloneable<EnvironmentConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EnvironmentConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<EnvironmentConfig> _parser; //Field offset: 0x0
	public const int NameFieldNumber = 1; //Field offset: 0x0
	public const int FrontConfigFieldNumber = 2; //Field offset: 0x0
	public const int PartiesFieldNumber = 3; //Field offset: 0x0
	public const int CharacterFieldNumber = 4; //Field offset: 0x0
	public const int VipFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<ServerConfig> _repeated_parties_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string name_; //Field offset: 0x18
	private ServerConfig frontConfig_; //Field offset: 0x20
	private readonly RepeatedField<ServerConfig> parties_; //Field offset: 0x28
	private string character_; //Field offset: 0x30
	private bool vip_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public string Character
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
	public ServerConfig FrontConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<EnvironmentConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public RepeatedField<ServerConfig> Parties
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool Vip
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static EnvironmentConfig() { }

	[DebuggerNonUserCode]
	public EnvironmentConfig() { }

	[DebuggerNonUserCode]
	public EnvironmentConfig(EnvironmentConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EnvironmentConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EnvironmentConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_Character() { }

	public static MessageDescriptor get_Descriptor() { }

	public ServerConfig get_FrontConfig() { }

	public string get_Name() { }

	public static MessageParser<EnvironmentConfig> get_Parser() { }

	public RepeatedField<ServerConfig> get_Parties() { }

	public bool get_Vip() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EnvironmentConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Character(string value) { }

	public void set_FrontConfig(ServerConfig value) { }

	public void set_Name(string value) { }

	public void set_Vip(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

