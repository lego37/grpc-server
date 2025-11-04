namespace Uncapped;

public struct FuzzySet
{
	public FuzzySetId SetId; //Field offset: 0x0
	public float A; //Field offset: 0x4
	public float B; //Field offset: 0x8
	public float C; //Field offset: 0xC
	public float D; //Field offset: 0x10
	public AnimationCurve Visual; //Field offset: 0x18

	public float CalculatePertinence(float testValue) { }

	private void InitVisual() { }

}

