namespace Steamworks.Data;

public struct DlcInformation
{
	[CompilerGenerated]
	private AppId <AppId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private bool <Available>k__BackingField; //Field offset: 0x10

	public internal AppId AppId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		internal set { } //Length: 3
	}

	public internal bool Available
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	[CompilerGenerated]
	[IsReadOnly]
	public AppId get_AppId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Available() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	[CompilerGenerated]
	internal void set_AppId(AppId value) { }

	[CompilerGenerated]
	internal void set_Available(bool value) { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

}

