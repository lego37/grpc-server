namespace Steamworks.Data;

internal struct ScreenshotHandle : IEquatable<ScreenshotHandle>, IComparable<ScreenshotHandle>
{
	public uint Value; //Field offset: 0x0

	public override int CompareTo(ScreenshotHandle other) { }

	public virtual bool Equals(object p) { }

	public override bool Equals(ScreenshotHandle p) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ScreenshotHandle a, ScreenshotHandle b) { }

	public static ScreenshotHandle op_Implicit(uint value) { }

	public static uint op_Implicit(ScreenshotHandle value) { }

	public static bool op_Inequality(ScreenshotHandle a, ScreenshotHandle b) { }

	public virtual string ToString() { }

}

