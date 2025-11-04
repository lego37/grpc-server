namespace CommonPb;

public sealed class LobbyPermissions : IMessage<LobbyPermissions>, IMessage, IEquatable<LobbyPermissions>, IDeepCloneable<LobbyPermissions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyPermissions <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<LobbyPermissions> _parser; //Field offset: 0x0
	public const int PermissionsFieldNumber = 1; //Field offset: 0x0
	public const int HostPermissionsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<RolePermissions> _repeated_permissions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<RolePermissions> permissions_; //Field offset: 0x18
	private RolePermissions hostPermissions_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RolePermissions HostPermissions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyPermissions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<RolePermissions> Permissions
	{
		 get { } //Length: 5
	}

	private static LobbyPermissions() { }

	[DebuggerNonUserCode]
	public LobbyPermissions() { }

	[DebuggerNonUserCode]
	public LobbyPermissions(LobbyPermissions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyPermissions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyPermissions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RolePermissions get_HostPermissions() { }

	public static MessageParser<LobbyPermissions> get_Parser() { }

	public RepeatedField<RolePermissions> get_Permissions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyPermissions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_HostPermissions(RolePermissions value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

