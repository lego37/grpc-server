namespace Uncapped;

public struct IntKey : IIntKey, IComparable, IComparable<IntKey`1<TElement>>, IEquatable<IntKey`1<TElement>>
{
	public static readonly IntKey<TElement> InvalidKey; //Field offset: 0x0
	public static readonly IntKey<TElement> CustomKey; //Field offset: 0x0
	[SerializeField]
	private uint _id; //Field offset: 0x0

	public override uint ID
	{
		 get { } //Length: 3
	}

	public override string Name
	{
		 get { } //Length: 286
	}

	public static Type TableType
	{
		 get { } //Length: 369
	}

	private static IntKey`1() { }

	public IntKey`1(uint incomingID) { }

	public override int CompareTo(IntKey<TElement> other) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(IntKey<TElement> other) { }

	public override uint get_ID() { }

	public override string get_Name() { }

	public static Type get_TableType() { }

	public virtual int GetHashCode() { }

	public bool IsValid() { }

	public static bool op_Equality(IntKey<TElement> lhs, IntKey<TElement> rhs) { }

	public static bool op_Inequality(IntKey<TElement> lhs, IntKey<TElement> rhs) { }

	private override int System.IComparable.CompareTo(object obj) { }

	public override uint ToProto() { }

	public virtual string ToString() { }

}

