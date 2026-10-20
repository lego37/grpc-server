namespace Doozy.Runtime.Reactor.Easings;

public class Bezier : IEasing
{
	[SerializeField]
	private float Ax; //Field offset: 0x10
	[SerializeField]
	private float Ay; //Field offset: 0x14
	[SerializeField]
	private float Bx; //Field offset: 0x18
	[SerializeField]
	private float By; //Field offset: 0x1C

	public Vector2 a
	{
		 get { } //Length: 19
	}

	public float ax
	{
		 get { } //Length: 6
	}

	public float ay
	{
		 get { } //Length: 6
	}

	public Vector2 b
	{
		 get { } //Length: 19
	}

	public float bx
	{
		 get { } //Length: 6
	}

	public float by
	{
		 get { } //Length: 6
	}

	public Bezier(float ax, float ay, float bx, float by) { }

	public Bezier(Vector2 a, Vector2 b) { }

	public Bezier(Bezier other) { }

	private static float A(float x, float y) { }

	private static float B(float x, float y) { }

	private static float C(float x) { }

	private static float CalcBezier(float t, float a, float b) { }

	private static float Calculate(float ax, float ay, float bx, float by, float t) { }

	private static float CalculateTime(float t, float a, float b) { }

	public static float Evaluate(Vector2 a, Vector2 b, float t) { }

	public static float Evaluate(float ax, float ay, float bx, float by, float t) { }

	public static float Evaluate(float progress, Ease ease) { }

	public override float Evaluate(float progress) { }

	public static float Evaluate(Bezier b, float t) { }

	public Vector2 get_a() { }

	public float get_ax() { }

	public float get_ay() { }

	public Vector2 get_b() { }

	public float get_bx() { }

	public float get_by() { }

	private static float GetSlope(float t, float a, float b) { }

}

