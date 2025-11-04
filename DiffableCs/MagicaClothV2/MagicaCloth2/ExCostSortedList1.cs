namespace MagicaCloth2;

public struct ExCostSortedList1 : IComparable<ExCostSortedList1>
{
	internal float cost; //Field offset: 0x0
	internal int data; //Field offset: 0x4

	public float Cost
	{
		 get { } //Length: 5
	}

	public int Count
	{
		 get { } //Length: 16
	}

	public int Data
	{
		 get { } //Length: 4
	}

	public bool IsValid
	{
		 get { } //Length: 14
	}

	public ExCostSortedList1(float invalidCost) { }

	public ExCostSortedList1(float invalidCost, int initData) { }

	public void Add(float cost, int item) { }

	public override int CompareTo(ExCostSortedList1 other) { }

	public float get_Cost() { }

	public int get_Count() { }

	public int get_Data() { }

	public bool get_IsValid() { }

	public virtual string ToString() { }

}

