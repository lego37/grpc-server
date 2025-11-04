namespace Steamworks.Data;

internal struct RemotePlaySessionID_t : IEquatable<RemotePlaySessionID_t>, IComparable<RemotePlaySessionID_t>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(RemotePlaySessionID_t other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(RemotePlaySessionID_t p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(RemotePlaySessionID_t a, RemotePlaySessionID_t b) { }

	public static RemotePlaySessionID_t op_Implicit(uint value) { }

	public static uint op_Implicit(RemotePlaySessionID_t value) { }

	public static bool op_Inequality(RemotePlaySessionID_t a, RemotePlaySessionID_t b) { }

	public virtual string ToString() { }

}

