namespace Doozy.Runtime.Common;

public abstract class CategoryNameId : IEquatable<CategoryNameId>
{
	public string Category; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public bool Custom; //Field offset: 0x20

	public static string defaultCategory
	{
		 get { } //Length: 49
	}

	public static string defaultName
	{
		 get { } //Length: 49
	}

	public bool isDefaultCategory
	{
		 get { } //Length: 117
	}

	public bool isDefaultId
	{
		 get { } //Length: 265
	}

	public bool isDefaultName
	{
		 get { } //Length: 117
	}

	protected CategoryNameId() { }

	protected CategoryNameId(string category, string name, bool custom = false) { }

	public override bool Equals(CategoryNameId other) { }

	public virtual bool Equals(object obj) { }

	public static string get_defaultCategory() { }

	public static string get_defaultName() { }

	public bool get_isDefaultCategory() { }

	public bool get_isDefaultId() { }

	public bool get_isDefaultName() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(CategoryNameId a, CategoryNameId b) { }

	public static bool op_Inequality(CategoryNameId a, CategoryNameId b) { }

	public virtual string ToString() { }

}

