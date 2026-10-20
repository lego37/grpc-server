namespace Uncapped;

public struct LightLimitingPriority
{
	public Light Light; //Field offset: 0x0
	[Tooltip("The higher the number is, the more important the light is and the more likely it will be displayed.")]
	public int Priority; //Field offset: 0x8

}

