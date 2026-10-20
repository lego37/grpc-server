namespace UnityEngine.Rendering.HighDefinition;

internal class WaterConsts
{
	public const int k_WaterHighBandCount = 3; //Field offset: 0x0
	public const float k_ScatteringRange = 0,75; //Field offset: 0x0
	public const float k_EnvRoughnessWindSpeed = 30; //Field offset: 0x0
	public const float k_MinScatteringAmplitude = 1; //Field offset: 0x0
	public const float k_RipplesMaxWindSpeed = 15; //Field offset: 0x0
	public const float k_RipplesBandSize = 10; //Field offset: 0x0
	public const float k_AgitationMinPatchSize = 25; //Field offset: 0x0
	public const float k_AgitationMaxPatchSize = 150; //Field offset: 0x0
	public const float k_SwellMaxRatio = 50; //Field offset: 0x0
	public const float k_SwellMinRatio = 5; //Field offset: 0x0
	public const float k_SwellMinPatchSize = 250; //Field offset: 0x0
	public const int k_TableResolution = 32; //Field offset: 0x0
	public const float k_SwellMaxPatchSize = 5000; //Field offset: 0x0
	public const int k_WaterTessellatedMeshResolution = 128; //Field offset: 0x0
	public const int k_WaterCausticsMeshNumQuads = 65536; //Field offset: 0x0
	public const int k_WaterCausticsMeshResolution = 256; //Field offset: 0x0
	public const float k_AgitationMaximumWindSpeed = 50; //Field offset: 0x0
	public const float k_SwellMaximumWindSpeedMpS = 69,44445; //Field offset: 0x0
	public const float k_SwellMaximumWindSpeed = 250; //Field offset: 0x0
	public const float k_MeterPerSecondToKilometerPerHour = 3,6; //Field offset: 0x0
	public const float k_KilometerPerHourToMeterPerSecond = 0,2777778; //Field offset: 0x0
	public const float k_WaterMaxChoppinessValue = 2,25; //Field offset: 0x0
	public const float k_PhillipsGravityConstant = 9,81; //Field offset: 0x0
	public const int k_WaterTessellatedMeshNumQuads = 16384; //Field offset: 0x0
	public static readonly Single[] k_MaximumAmplitudeTable; //Field offset: 0x0

	private static WaterConsts() { }

	public WaterConsts() { }

}

