namespace Steamworks.Data;

public struct PublishedFileId : IEquatable<PublishedFileId>, IComparable<PublishedFileId>
{
	public ulong Value; //Field offset: 0x0

	public override int CompareTo(PublishedFileId other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(PublishedFileId p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(PublishedFileId a, PublishedFileId b) { }

	public static PublishedFileId op_Implicit(ulong value) { }

	public static ulong op_Implicit(PublishedFileId value) { }

	public static bool op_Inequality(PublishedFileId a, PublishedFileId b) { }

	public virtual string ToString() { }

}

