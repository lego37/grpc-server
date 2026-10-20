namespace Uncapped.Collections;

public class SparseSetCollisionException : Exception
{
	[CompilerGenerated]
	private readonly uint <NewValue>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly uint <ExistingValue>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly int <SparseIndex>k__BackingField; //Field offset: 0x98

	public uint ExistingValue
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public uint NewValue
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public int SparseIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	internal SparseSetCollisionException(uint newValue, uint existingValue, int sparseIndex) { }

	[CompilerGenerated]
	public uint get_ExistingValue() { }

	[CompilerGenerated]
	public uint get_NewValue() { }

	[CompilerGenerated]
	public int get_SparseIndex() { }

}

