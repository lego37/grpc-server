namespace Uncapped;

public class SpectatorPlaybackSettings
{
	[Range(0.25, 16)]
	public float MinPlaybackSpeed; //Field offset: 0x10
	[Range(1, 16)]
	public float MaxPlaybackSpeed; //Field offset: 0x14
	public SpectatorPlaybackScalar SfxPitchPlayback; //Field offset: 0x18
	public SpectatorPlaybackScalar MusicPitchPlayback; //Field offset: 0x20
	public SpectatorPlaybackScalar AnimationPlaybackSpeed; //Field offset: 0x28
	public SpectatorPlaybackScalar VfxPlaybackSpeed; //Field offset: 0x30
	public SpectatorPlaybackScalar ReplayDistortion; //Field offset: 0x38

	public SpectatorPlaybackSettings() { }

}

