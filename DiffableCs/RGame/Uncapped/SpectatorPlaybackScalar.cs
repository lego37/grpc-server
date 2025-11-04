namespace Uncapped;

public class SpectatorPlaybackScalar
{
	[Range(0.05, 1)]
	public float LogScalar; //Field offset: 0x10
	[Tooltip("Set to true when the playback speed is less than 1.0 to apply exact 1:1 linear scaling.\ne.g. at 50% playback speed, the scalar will be 0.5, at 25% playback speed, the scalar will be 0.25")]
	public bool UseTruePlaybackScalingInSloMo; //Field offset: 0x14

	public SpectatorPlaybackScalar() { }

	public float GetScaledValue(float playbackSpeed) { }

}

