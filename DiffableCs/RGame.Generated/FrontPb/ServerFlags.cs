namespace FrontPb;

public sealed class ServerFlags : IMessage<ServerFlags>, IMessage, IEquatable<ServerFlags>, IDeepCloneable<ServerFlags>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServerFlags <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<ServerFlags> _parser; //Field offset: 0x0
	public const int TwoVsTwoEnabledFieldNumber = 1; //Field offset: 0x0
	public const int CustomGamesEnabledFieldNumber = 2; //Field offset: 0x0
	public const int SpectatingEnabledFieldNumber = 3; //Field offset: 0x0
	public const int EuRegionEnabledFieldNumber = 4; //Field offset: 0x0
	public const int AsiaRegionEnabledFieldNumber = 5; //Field offset: 0x0
	public const int UsRegionEnabledFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool twoVsTwoEnabled_; //Field offset: 0x18
	private bool customGamesEnabled_; //Field offset: 0x19
	private bool spectatingEnabled_; //Field offset: 0x1A
	private bool euRegionEnabled_; //Field offset: 0x1B
	private bool asiaRegionEnabled_; //Field offset: 0x1C
	private bool usRegionEnabled_; //Field offset: 0x1D

	[DebuggerNonUserCode]
	public bool AsiaRegionEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool CustomGamesEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool EuRegionEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServerFlags> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool SpectatingEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool TwoVsTwoEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool UsRegionEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static ServerFlags() { }

	[DebuggerNonUserCode]
	public ServerFlags() { }

	[DebuggerNonUserCode]
	public ServerFlags(ServerFlags other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServerFlags Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServerFlags other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AsiaRegionEnabled() { }

	public bool get_CustomGamesEnabled() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_EuRegionEnabled() { }

	public static MessageParser<ServerFlags> get_Parser() { }

	public bool get_SpectatingEnabled() { }

	public bool get_TwoVsTwoEnabled() { }

	public bool get_UsRegionEnabled() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServerFlags other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AsiaRegionEnabled(bool value) { }

	public void set_CustomGamesEnabled(bool value) { }

	public void set_EuRegionEnabled(bool value) { }

	public void set_SpectatingEnabled(bool value) { }

	public void set_TwoVsTwoEnabled(bool value) { }

	public void set_UsRegionEnabled(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

