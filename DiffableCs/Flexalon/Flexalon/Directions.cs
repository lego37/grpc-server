namespace Flexalon;

[DefaultMember("Item")]
public struct Directions
{
	private static Directions _zero; //Field offset: 0x0
	private Single[] _values; //Field offset: 0x0

	public float Back
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public float Bottom
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public Vector3 Center
	{
		 get { } //Length: 131
	}

	public float Front
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public float Item
	{
		 get { } //Length: 44
	}

	public float Item
	{
		 get { } //Length: 44
	}

	public float Left
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public float Right
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public Vector3 Size
	{
		 get { } //Length: 111
	}

	public float Top
	{
		 get { } //Length: 39
		 set { } //Length: 39
	}

	public static Directions zero
	{
		 get { } //Length: 83
	}

	private static Directions() { }

	public Directions(Single[] values) { }

	public virtual bool Equals(object obj) { }

	public float get_Back() { }

	public float get_Bottom() { }

	public Vector3 get_Center() { }

	public float get_Front() { }

	public float get_Item(Direction key) { }

	public float get_Item(int key) { }

	public float get_Left() { }

	public float get_Right() { }

	public Vector3 get_Size() { }

	public float get_Top() { }

	public static Directions get_zero() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Directions a, Directions b) { }

	public static bool op_Inequality(Directions a, Directions b) { }

	public void set_Back(float value) { }

	public void set_Bottom(float value) { }

	public void set_Front(float value) { }

	public void set_Left(float value) { }

	public void set_Right(float value) { }

	public void set_Top(float value) { }

	public virtual string ToString() { }

}

