namespace CommonPb;

public sealed class RolePermissions : IMessage<RolePermissions>, IMessage, IEquatable<RolePermissions>, IDeepCloneable<RolePermissions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RolePermissions <.cctor>b__32_0() { }

		internal int <.cctor>b__32_1(PermissionType x) { }

		internal PermissionType <.cctor>b__32_2(int x) { }

	}

	private static readonly MessageParser<RolePermissions> _parser; //Field offset: 0x0
	public const int RoleFieldNumber = 1; //Field offset: 0x0
	public const int AllowedActionsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<PermissionType> _repeated_allowedActions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LobbyRole role_; //Field offset: 0x18
	private readonly RepeatedField<PermissionType> allowedActions_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<PermissionType> AllowedActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<RolePermissions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public LobbyRole Role
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static RolePermissions() { }

	[DebuggerNonUserCode]
	public RolePermissions() { }

	[DebuggerNonUserCode]
	public RolePermissions(RolePermissions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RolePermissions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(RolePermissions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<PermissionType> get_AllowedActions() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<RolePermissions> get_Parser() { }

	public LobbyRole get_Role() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RolePermissions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Role(LobbyRole value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

