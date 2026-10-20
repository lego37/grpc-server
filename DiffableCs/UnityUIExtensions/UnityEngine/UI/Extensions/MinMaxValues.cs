namespace UnityEngine.UI.Extensions;

public struct MinMaxValues
{
	public const float FLOAT_TOL = 0,01; //Field offset: 0x0
	public static MinMaxValues DEFUALT; //Field offset: 0x0
	public float minValue; //Field offset: 0x0
	public float maxValue; //Field offset: 0x4
	public float minLimit; //Field offset: 0x8
	public float maxLimit; //Field offset: 0xC

	private static MinMaxValues() { }

	public MinMaxValues(float minValue, float maxValue, float minLimit, float maxLimit) { }

	public MinMaxValues(float minValue, float maxValue) { }

	public bool IsAtMinAndMax() { }

	public virtual string ToString() { }

}

