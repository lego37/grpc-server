namespace Uncapped.Systems.Settings;

public class DirectionalSectorSystemSettings
{
	[Range(1, 16)]
	public int SectorCount; //Field offset: 0x10
	public int RepresentativePerSituation; //Field offset: 0x14
	[Tooltip("tuning should be relative to distance sound can be heard")]
	public float MaxRepresentativeDistance; //Field offset: 0x18
	[Range(1, 100)]
	public float InnerRadius; //Field offset: 0x1C
	[Range(1, 300)]
	public float OutterRadius; //Field offset: 0x20
	[Range(0, 1)]
	[Tooltip("percentage of total entity to sample")]
	public float SampleRate; //Field offset: 0x24
	[Tooltip("Atleast this many entity is considered and not ingored when calculate groups")]
	public int MinSampleSize; //Field offset: 0x28
	[Range(0, 50)]
	public float DebugFontSize; //Field offset: 0x2C

	public DirectionalSectorSystemSettings() { }

}

