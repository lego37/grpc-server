namespace GamePb;

public sealed class MapConfig : IMessage<MapConfig>, IMessage, IEquatable<MapConfig>, IDeepCloneable<MapConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MapConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<MapConfig> _parser; //Field offset: 0x0
	public const int AssetRuntimeKeyFieldNumber = 1; //Field offset: 0x0
	public const int DisplayNameFieldNumber = 2; //Field offset: 0x0
	public const int CheckSumFieldNumber = 3; //Field offset: 0x0
	public const int CellDataFieldNumber = 5; //Field offset: 0x0
	public const int AlliancesFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<Alliance> _repeated_alliances_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string assetRuntimeKey_; //Field offset: 0x18
	private string displayName_; //Field offset: 0x20
	private uint checkSum_; //Field offset: 0x28
	private ByteString cellData_; //Field offset: 0x30
	private readonly RepeatedField<Alliance> alliances_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public RepeatedField<Alliance> Alliances
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public string AssetRuntimeKey
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public ByteString CellData
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public uint CheckSum
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string DisplayName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<MapConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static MapConfig() { }

	[DebuggerNonUserCode]
	public MapConfig() { }

	[DebuggerNonUserCode]
	public MapConfig(MapConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MapConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MapConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<Alliance> get_Alliances() { }

	public string get_AssetRuntimeKey() { }

	public ByteString get_CellData() { }

	public uint get_CheckSum() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_DisplayName() { }

	public static MessageParser<MapConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MapConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AssetRuntimeKey(string value) { }

	public void set_CellData(ByteString value) { }

	public void set_CheckSum(uint value) { }

	public void set_DisplayName(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

