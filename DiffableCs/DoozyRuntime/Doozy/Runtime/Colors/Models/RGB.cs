namespace Doozy.Runtime.Colors.Models;

public struct RGB
{
	internal struct B
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 255; //Field offset: 0x0

	}

	internal struct G
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 255; //Field offset: 0x0

	}

	internal struct R
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 255; //Field offset: 0x0

	}

	public float r; //Field offset: 0x0
	public float g; //Field offset: 0x4
	public float b; //Field offset: 0x8

	public RGB(float r, float g, float b) { }

	public RGB Copy() { }

	public Vector3 Factorize() { }

	private int FactorizeColor(float value, float min, float max, float f) { }

	public Color ToColor(float alpha = 1) { }

	public string ToHEX(bool addHashTag = true) { }

	public HSL ToHSL() { }

	public HSV ToHSV() { }

	public string ToString(bool factorize = false) { }

	public RGB Validate() { }

	private float ValidateColor(float value, float min, float max) { }

}

