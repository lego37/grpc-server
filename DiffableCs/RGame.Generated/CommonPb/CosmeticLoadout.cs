namespace CommonPb;

public sealed class CosmeticLoadout : IMessage<CosmeticLoadout>, IMessage, IEquatable<CosmeticLoadout>, IDeepCloneable<CosmeticLoadout>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CosmeticLoadout <.cctor>b__82_0() { }

	}

	private static readonly MessageParser<CosmeticLoadout> _parser; //Field offset: 0x0
	public const int Emote4FieldNumber = 11; //Field offset: 0x0
	public const int Emote3FieldNumber = 10; //Field offset: 0x0
	public const int Emote2FieldNumber = 9; //Field offset: 0x0
	public const int Emote1FieldNumber = 8; //Field offset: 0x0
	public const int BannerFieldNumber = 7; //Field offset: 0x0
	public const int SprayFieldNumber = 12; //Field offset: 0x0
	public const int WorkerSkinFieldNumber = 5; //Field offset: 0x0
	public const int PortraitFieldNumber = 6; //Field offset: 0x0
	public const int HqSkinFieldNumber = 3; //Field offset: 0x0
	public const int ArmyColorFieldNumber = 2; //Field offset: 0x0
	public const int ExpansionSkinFieldNumber = 4; //Field offset: 0x0
	public const int FatalityFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Cosmetic fatality_; //Field offset: 0x18
	private Cosmetic armyColor_; //Field offset: 0x20
	private Cosmetic hqSkin_; //Field offset: 0x28
	private Cosmetic expansionSkin_; //Field offset: 0x30
	private Cosmetic workerSkin_; //Field offset: 0x38
	private Cosmetic portrait_; //Field offset: 0x40
	private Cosmetic banner_; //Field offset: 0x48
	private Cosmetic emote1_; //Field offset: 0x50
	private Cosmetic emote2_; //Field offset: 0x58
	private Cosmetic emote3_; //Field offset: 0x60
	private Cosmetic emote4_; //Field offset: 0x68
	private Cosmetic spray_; //Field offset: 0x70

	[DebuggerNonUserCode]
	public Cosmetic ArmyColor
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Banner
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Cosmetic Emote1
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Emote2
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Emote3
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Emote4
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic ExpansionSkin
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Fatality
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic HqSkin
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<CosmeticLoadout> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Cosmetic Portrait
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic Spray
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Cosmetic WorkerSkin
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static CosmeticLoadout() { }

	[DebuggerNonUserCode]
	public CosmeticLoadout() { }

	[DebuggerNonUserCode]
	public CosmeticLoadout(CosmeticLoadout other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CosmeticLoadout Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CosmeticLoadout other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public Cosmetic get_ArmyColor() { }

	public Cosmetic get_Banner() { }

	public static MessageDescriptor get_Descriptor() { }

	public Cosmetic get_Emote1() { }

	public Cosmetic get_Emote2() { }

	public Cosmetic get_Emote3() { }

	public Cosmetic get_Emote4() { }

	public Cosmetic get_ExpansionSkin() { }

	public Cosmetic get_Fatality() { }

	public Cosmetic get_HqSkin() { }

	public static MessageParser<CosmeticLoadout> get_Parser() { }

	public Cosmetic get_Portrait() { }

	public Cosmetic get_Spray() { }

	public Cosmetic get_WorkerSkin() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CosmeticLoadout other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyColor(Cosmetic value) { }

	public void set_Banner(Cosmetic value) { }

	public void set_Emote1(Cosmetic value) { }

	public void set_Emote2(Cosmetic value) { }

	public void set_Emote3(Cosmetic value) { }

	public void set_Emote4(Cosmetic value) { }

	public void set_ExpansionSkin(Cosmetic value) { }

	public void set_Fatality(Cosmetic value) { }

	public void set_HqSkin(Cosmetic value) { }

	public void set_Portrait(Cosmetic value) { }

	public void set_Spray(Cosmetic value) { }

	public void set_WorkerSkin(Cosmetic value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

