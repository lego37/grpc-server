namespace Uncapped;

public class SpectatorCameraSettings
{
	[Range(0.05, 5)]
	[Tooltip("Predictive panning - how far into the future should the camera peek at to start movement")]
	public float SecondsToLookAhead; //Field offset: 0x10
	[Range(0.05, 5)]
	[Tooltip("Min duration to move camera (used during replay or live spectating when at latest frame simulated")]
	public float MinSecondsToTween; //Field offset: 0x14
	[Range(0.05, 5)]
	[Tooltip("Max duration to move camera during replays when enough future frames simulated to support predictive panning")]
	public float MaxSecondsToTween; //Field offset: 0x18
	[Range(0.1, 2)]
	[Tooltip("What percentage of the screen does the camera need to move before considered a camera cut?")]
	public float ScreenDisplacementCutThreshold; //Field offset: 0x1C

	public SpectatorCameraSettings() { }

}

