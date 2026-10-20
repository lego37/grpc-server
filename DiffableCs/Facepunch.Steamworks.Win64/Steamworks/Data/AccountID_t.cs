namespace Steamworks.Data;

internal struct AccountID_t : IEquatable<AccountID_t>, IComparable<AccountID_t>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(AccountID_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(AccountID_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(AccountID_t a, AccountID_t b) { }

	public static AccountID_t op_Implicit(uint value) { }

	public static uint op_Implicit(AccountID_t value) { }

	public static bool op_Inequality(AccountID_t a, AccountID_t b) { }

	public virtual string ToString() { }

}

