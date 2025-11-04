namespace Uncapped.Collections;

[DefaultMember("Item")]
public interface IReadOnlySparseSet : IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>, IEnumerable<UInt32>, IEnumerable
{

	public int Capacity
	{
		 get { } //Length: 0
	}

	public uint Item
	{
		 get { } //Length: 0
	}

	public int MaxValue
	{
		 get { } //Length: 0
	}

	public bool UsesValueMasking
	{
		 get { } //Length: 0
	}

	public uint ValueMask
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<UInt32> Values
	{
		 get { } //Length: 0
	}

	public void CopyTo(UInt32[] array, int arrayIndex) { }

	public int get_Capacity() { }

	public uint get_Item(int index) { }

	public int get_MaxValue() { }

	public bool get_UsesValueMasking() { }

	public uint get_ValueMask() { }

	public ReadOnlySpan<UInt32> get_Values() { }

	public Enumerator GetEnumerator() { }

	public int GetIndex(uint item) { }

	public bool TryFindIndex(uint item, out int index) { }

}

