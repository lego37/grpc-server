namespace Steamworks.Data;

internal struct NumericalFilter
{
	[CompilerGenerated]
	private string <Key>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <Value>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LobbyComparison <Comparer>k__BackingField; //Field offset: 0xC

	public internal LobbyComparison Comparer
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal string Key
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal int Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal NumericalFilter(string k, int v, LobbyComparison c) { }

	[CompilerGenerated]
	[IsReadOnly]
	public LobbyComparison get_Comparer() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Key() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Value() { }

	[CompilerGenerated]
	internal void set_Comparer(LobbyComparison value) { }

	[CompilerGenerated]
	internal void set_Key(string value) { }

	[CompilerGenerated]
	internal void set_Value(int value) { }

}

