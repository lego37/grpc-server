namespace Uncapped.Systems.Settings;

public class DynamicResolutionSettings
{
	public float ProportionalGain; //Field offset: 0x10
	public float IntegralGain; //Field offset: 0x14
	public float DerivativeGain; //Field offset: 0x18
	public float DerivativeFilterCoefficient; //Field offset: 0x1C
	public float TargetGpuFrameTimeReservePercent; //Field offset: 0x20

	public DynamicResolutionSettings() { }

}

