namespace Uncapped;

public class ABTestingProbabilityValue
{
	[Range(0, 1)]
	public double Value; //Field offset: 0x10
	public Vector2Int RatingRange; //Field offset: 0x18

	public ABTestingProbabilityValue() { }

	public ABTestingProbabilityValue ToProto() { }

}

