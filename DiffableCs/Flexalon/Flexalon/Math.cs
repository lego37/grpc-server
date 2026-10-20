namespace Flexalon;

public static class Math
{
	public static readonly float MaxValue; //Field offset: 0x0
	public static readonly Vector3 MaxVector; //Field offset: 0x4

	private static Math() { }

	public static Vector3 Abs(Vector3 v) { }

	public static Vector3 Align(Vector3 childSize, Vector3 parentSize, Align horizontal, Align vertical, Align depth) { }

	public static Vector3 Align(Vector3 childSize, Vector3 parentSize, Align parentHorizontal, Align parentVertical, Align parentDepth, Align childHorizontal, Align childVertical, Align childDepth) { }

	public static float Align(Vector3 childSize, Vector3 parentSize, Axis axis, Align parentAlign, Align childAlign) { }

	public static float Align(Vector3 childSize, Vector3 parentSize, int axis, Align parentAlign, Align childAlign) { }

	public static float Align(Vector3 childSize, Vector3 parentSize, Axis axis, Align align) { }

	public static float Align(Vector3 childSize, Vector3 parentSize, int axis, Align align) { }

	public static float Align(float childSize, float parentSize, Align align) { }

	public static float Align(float childSize, float parentSize, Align parentAlign, Align childAlign) { }

	public static Vector3 Align(Vector3 size, Align horizontal, Align vertical, Align depth) { }

	public static float Align(Vector3 size, int axis, Align align) { }

	public static float Align(float size, Align align) { }

	public static Vector3 Clamp(Vector3 v, Vector3 min, Vector3 max) { }

	public static Bounds CreateRotatedBounds(Vector3 center, Vector3 size, Quaternion rotation) { }

	public static Vector3 Div(Vector3 a, Vector3 b) { }

	public static Axis GetAxisFromDirection(Direction direction) { }

	public static Axis GetAxisFromDirection(int direction) { }

	public static ValueTuple<Direction, Direction> GetDirectionsFromAxis(Axis axis) { }

	public static ValueTuple<Direction, Direction> GetDirectionsFromAxis(int axis) { }

	public static Direction GetOppositeDirection(Direction direction) { }

	public static Direction GetOppositeDirection(int direction) { }

	public static ValueTuple<Int32, Int32> GetOtherAxes(int axis) { }

	public static ValueTuple<Axis, Axis> GetOtherAxes(Axis axis) { }

	public static ValueTuple<Axis, Axis> GetPlaneAxes(Plane plane) { }

	public static ValueTuple<Int32, Int32> GetPlaneAxesInt(Plane plane) { }

	public static float GetPositiveFromDirection(int direction) { }

	public static float GetPositiveFromDirection(Direction direction) { }

	public static int GetThirdAxis(int axis1, int axis2) { }

	public static Axis GetThirdAxis(Axis axis1, Axis axis2) { }

	public static Vector3 GetVectorFromAxis(Axis axis) { }

	public static Vector3 GetVectorFromAxis(int axis) { }

	public static Vector3 GetVectorFromDirection(int direction) { }

	public static Vector3 GetVectorFromDirection(Direction direction) { }

	public static Bounds MeasureComponentBounds(Bounds componentBounds, FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public static Bounds MeasureComponentBounds2D(Bounds componentBounds, FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public static Vector3 Mul(Vector3 a, Vector3 b) { }

	public static Bounds RotateBounds(Bounds bounds, Quaternion rotation) { }

	public static Bounds ScaleBounds(Bounds bounds, Vector3 scale) { }

}

