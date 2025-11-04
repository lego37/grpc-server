namespace Uncapped.Extensions;

[Extension]
public static class BoundsExtensions
{
	public static readonly Bounds EmptyBounds; //Field offset: 0x0
	public static readonly BoundingSphere EmptyBoundingSphere; //Field offset: 0x18

	[Extension]
	public static BoundingSphere ToBoundingSphere(Bounds bounds) { }

}

