namespace GamePb;

public sealed class DebugCommand : IMessage<DebugCommand>, IMessage, IEquatable<DebugCommand>, IDeepCloneable<DebugCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugCommand <.cctor>b__64_0() { }

	}

	internal enum CommandOneofCase
	{
		None = 0,
		ModifyPlayerControl = 1,
		ModifyDamage = 2,
		ModifyFogOfWar = 3,
		KillAllCombatUnit = 4,
		AddResources = 5,
		Teleport = 6,
		KillUnits = 7,
		UpdateGameConfig = 8,
		ChangeArmy = 9,
	}

	private static readonly MessageParser<DebugCommand> _parser; //Field offset: 0x0
	public const int ModifyPlayerControlFieldNumber = 1; //Field offset: 0x0
	public const int ModifyDamageFieldNumber = 2; //Field offset: 0x0
	public const int ModifyFogOfWarFieldNumber = 3; //Field offset: 0x0
	public const int KillAllCombatUnitFieldNumber = 4; //Field offset: 0x0
	public const int AddResourcesFieldNumber = 5; //Field offset: 0x0
	public const int TeleportFieldNumber = 6; //Field offset: 0x0
	public const int KillUnitsFieldNumber = 7; //Field offset: 0x0
	public const int UpdateGameConfigFieldNumber = 8; //Field offset: 0x0
	public const int ChangeArmyFieldNumber = 9; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object command_; //Field offset: 0x18
	private CommandOneofCase commandCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public DebugAddResourceCommand AddResources
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugChangeArmyCommand ChangeArmy
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CommandOneofCase CommandCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public DebugKillAllCombatUnitCommand KillAllCombatUnit
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugKillUnitsCommand KillUnits
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugModifyDamageCommand ModifyDamage
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugModifyFogOfWarCommand ModifyFogOfWar
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugModifyPlayerControlCommand ModifyPlayerControl
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public DebugTeleportCommand Teleport
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugUpdateGameConfigCommand UpdateGameConfig
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static DebugCommand() { }

	[DebuggerNonUserCode]
	public DebugCommand() { }

	[DebuggerNonUserCode]
	public DebugCommand(DebugCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearCommand() { }

	[DebuggerNonUserCode]
	public override DebugCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DebugAddResourceCommand get_AddResources() { }

	public DebugChangeArmyCommand get_ChangeArmy() { }

	public CommandOneofCase get_CommandCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public DebugKillAllCombatUnitCommand get_KillAllCombatUnit() { }

	public DebugKillUnitsCommand get_KillUnits() { }

	public DebugModifyDamageCommand get_ModifyDamage() { }

	public DebugModifyFogOfWarCommand get_ModifyFogOfWar() { }

	public DebugModifyPlayerControlCommand get_ModifyPlayerControl() { }

	public static MessageParser<DebugCommand> get_Parser() { }

	public DebugTeleportCommand get_Teleport() { }

	public DebugUpdateGameConfigCommand get_UpdateGameConfig() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugCommand other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AddResources(DebugAddResourceCommand value) { }

	public void set_ChangeArmy(DebugChangeArmyCommand value) { }

	public void set_KillAllCombatUnit(DebugKillAllCombatUnitCommand value) { }

	public void set_KillUnits(DebugKillUnitsCommand value) { }

	public void set_ModifyDamage(DebugModifyDamageCommand value) { }

	public void set_ModifyFogOfWar(DebugModifyFogOfWarCommand value) { }

	public void set_ModifyPlayerControl(DebugModifyPlayerControlCommand value) { }

	public void set_Teleport(DebugTeleportCommand value) { }

	public void set_UpdateGameConfig(DebugUpdateGameConfigCommand value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

