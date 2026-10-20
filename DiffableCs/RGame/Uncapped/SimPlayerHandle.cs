namespace Uncapped;

public struct SimPlayerHandle : IEquatable<SimPlayerHandle>
{
	[CompilerGenerated]
	private readonly ulong <SteamId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsAliased>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly uint <AiProfileId>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly long <PlayerNameLocKeyId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <AliasAwareName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <PlayerName>k__BackingField; //Field offset: 0x20

	public uint AiProfileId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string AliasAwareName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public bool IsAliased
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string PlayerName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public long PlayerNameLocKeyId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ulong SteamId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SimPlayerHandle(ulong steamId, bool aliased, string playerName, uint aiProfileId, long playerNameLocKeyId) { }

	public virtual bool Equals(object obj) { }

	public bool Equals(JoinedPlayer other) { }

	public bool Equals(PlayerGameHandle other) { }

	public override bool Equals(SimPlayerHandle other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AiProfileId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_AliasAwareName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsAliased() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_PlayerName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_PlayerNameLocKeyId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_SteamId() { }

	public virtual int GetHashCode() { }

	public bool IsAI() { }

	private int LocIdOrNameHash() { }

	private bool MatchesOtherLocIdOrName(long otherLocId, string otherName) { }

	public static bool op_Equality(SimPlayerHandle x, SimPlayerHandle y) { }

	public static bool op_Inequality(SimPlayerHandle x, SimPlayerHandle y) { }

	[CompilerGenerated]
	public void set_AiProfileId(uint value) { }

	[CompilerGenerated]
	public void set_AliasAwareName(string value) { }

	[CompilerGenerated]
	public void set_IsAliased(bool value) { }

	[CompilerGenerated]
	public void set_PlayerName(string value) { }

	[CompilerGenerated]
	public void set_PlayerNameLocKeyId(long value) { }

	[CompilerGenerated]
	public void set_SteamId(ulong value) { }

	public virtual string ToString() { }

}

