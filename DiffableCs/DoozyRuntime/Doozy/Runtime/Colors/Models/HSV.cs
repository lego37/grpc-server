namespace Doozy.Runtime.Colors.Models;

public struct HSV
{
	internal struct H
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 360; //Field offset: 0x0

	}

	internal struct S
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 100; //Field offset: 0x0

	}

	internal struct V
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 100; //Field offset: 0x0

	}

	public float h; //Field offset: 0x0
	public float s; //Field offset: 0x4
	public float v; //Field offset: 0x8

	public HSV(float h, float s, float v) { }

	public HSV Copy() { }

	public Vector3 Factorize() { }

	private int FactorizeColor(float value, float min, float max, float f) { }

	public Color ToColor(float alpha = 1) { }

	public RGB ToRGB() { }

	public string ToString(bool factorize = false) { }

	public HSV Validate() { }

	private float ValidateColor(float value, float min, float max) { }

}

