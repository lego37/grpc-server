namespace System;

[IsReadOnly]
public struct Index : IEquatable<Index>
{
	private readonly int _value; //Field offset: 0x0

	public bool IsFromEnd
	{
		 get { } //Length: 6
	}

	public int Value
	{
		 get { } //Length: 9
	}

	private Index(int value) { }

	public virtual bool Equals(object value) { }

	public override bool Equals(Index other) { }

	public static Index FromStart(int value) { }

	public bool get_IsFromEnd() { }

	public int get_Value() { }

	public virtual int GetHashCode() { }

	public static Index op_Implicit(int value) { }

	public virtual string ToString() { }

	private string ToStringFromEnd() { }

}

