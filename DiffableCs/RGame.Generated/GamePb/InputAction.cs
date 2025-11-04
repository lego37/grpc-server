namespace GamePb;

public sealed class InputAction : IMessage<InputAction>, IMessage, IEquatable<InputAction>, IDeepCloneable<InputAction>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InputAction <.cctor>b__48_0() { }

	}

	internal enum ActionOneofCase
	{
		None = 0,
		ExecuteCommand = 1,
		CreateEntity = 2,
		JoinArmy = 3,
		DebugCommand = 4,
		UiCommand = 5,
	}

	private static readonly MessageParser<InputAction> _parser; //Field offset: 0x0
	public const int ExecuteCommandFieldNumber = 1; //Field offset: 0x0
	public const int CreateEntityFieldNumber = 2; //Field offset: 0x0
	public const int JoinArmyFieldNumber = 3; //Field offset: 0x0
	public const int DebugCommandFieldNumber = 4; //Field offset: 0x0
	public const int UiCommandFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object action_; //Field offset: 0x18
	private ActionOneofCase actionCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public ActionOneofCase ActionCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public CreateEntityAction CreateEntity
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugCommand DebugCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ExecuteCommand ExecuteCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JoinArmyAction JoinArmy
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<InputAction> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public UICommand UiCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static InputAction() { }

	[DebuggerNonUserCode]
	public InputAction() { }

	[DebuggerNonUserCode]
	public InputAction(InputAction other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearAction() { }

	[DebuggerNonUserCode]
	public override InputAction Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InputAction other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ActionOneofCase get_ActionCase() { }

	public CreateEntityAction get_CreateEntity() { }

	public DebugCommand get_DebugCommand() { }

	public static MessageDescriptor get_Descriptor() { }

	public ExecuteCommand get_ExecuteCommand() { }

	public JoinArmyAction get_JoinArmy() { }

	public static MessageParser<InputAction> get_Parser() { }

	public UICommand get_UiCommand() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InputAction other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateEntity(CreateEntityAction value) { }

	public void set_DebugCommand(DebugCommand value) { }

	public void set_ExecuteCommand(ExecuteCommand value) { }

	public void set_JoinArmy(JoinArmyAction value) { }

	public void set_UiCommand(UICommand value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

