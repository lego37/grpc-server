namespace Doozy.Runtime.Colors.Models;

public struct HSL
{
	internal struct H
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 360; //Field offset: 0x0

	}

	internal struct L
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 100; //Field offset: 0x0

	}

	internal struct S
	{
		public const float MIN = 0; //Field offset: 0x0
		public const float MAX = 1; //Field offset: 0x0
		public const int F = 100; //Field offset: 0x0

	}

	public float h; //Field offset: 0x0
	public float s; //Field offset: 0x4
	public float l; //Field offset: 0x8

	public HSL(float h, float s, float l) { }

	public HSL Copy() { }

	public Vector3 Factorize() { }

	private int FactorizeColor(float value, float min, float max, float f) { }

	public Color ToColor(float alpha = 1) { }

	public RGB ToRGB() { }

	public string ToString(bool factorize = false) { }

	public HSL Validate() { }

	private float ValidateColor(float value, float min, float max) { }

}

