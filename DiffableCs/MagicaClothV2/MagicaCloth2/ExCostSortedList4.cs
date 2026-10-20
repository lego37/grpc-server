namespace MagicaCloth2;

public struct ExCostSortedList4
{
	internal float4 costs; //Field offset: 0x0
	internal int4 data; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 41
	}

	public bool IsValid
	{
		 get { } //Length: 14
	}

	public float MaxCost
	{
		 get { } //Length: 36
	}

	public float MinCost
	{
		 get { } //Length: 5
	}

	public ExCostSortedList4(float invalidCost) { }

	public bool Add(float cost, int item) { }

	public bool Contains(int item) { }

	public int get_Count() { }

	public bool get_IsValid() { }

	public float get_MaxCost() { }

	public float get_MinCost() { }

	public int indexOf(int item) { }

	public void RemoveItem(int item) { }

	public virtual string ToString() { }

}

