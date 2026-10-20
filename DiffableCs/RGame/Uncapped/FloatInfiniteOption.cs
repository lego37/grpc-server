namespace Uncapped;

public struct FloatInfiniteOption
{
	public bool Infinite; //Field offset: 0x0
	[SerializeField]
	private float _value; //Field offset: 0x4

	public FloatInfiniteOption(bool infinite, float value) { }

	public float GetNonInfiniteValue(float defaultValue) { }

	public bool TryGetValue(out float value) { }

}

