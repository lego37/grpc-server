namespace Steamworks.Data;

internal struct PublishedFileUpdateHandle_t : IEquatable<PublishedFileUpdateHandle_t>, IComparable<PublishedFileUpdateHandle_t>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(PublishedFileUpdateHandle_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(PublishedFileUpdateHandle_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(PublishedFileUpdateHandle_t a, PublishedFileUpdateHandle_t b) { }

	public static PublishedFileUpdateHandle_t op_Implicit(ulong value) { }

	public static ulong op_Implicit(PublishedFileUpdateHandle_t value) { }

	public static bool op_Inequality(PublishedFileUpdateHandle_t a, PublishedFileUpdateHandle_t b) { }

	public virtual string ToString() { }

}

