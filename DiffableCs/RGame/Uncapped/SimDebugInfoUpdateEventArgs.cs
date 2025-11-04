namespace Uncapped;

[IsReadOnly]
public struct SimDebugInfoUpdateEventArgs
{
	[CompilerGenerated]
	private readonly SimDebugInfoBuffer <SimDebugInfo>k__BackingField; //Field offset: 0x0

	public SimDebugInfoBuffer SimDebugInfo
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SimDebugInfoUpdateEventArgs(SimDebugInfoBuffer simDebugInfo) { }

	[CompilerGenerated]
	public SimDebugInfoBuffer get_SimDebugInfo() { }

}

