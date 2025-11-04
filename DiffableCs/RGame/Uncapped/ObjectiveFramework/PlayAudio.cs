namespace Uncapped.ObjectiveFramework;

[MovedFrom(True, null, null, "PlayAudioOnCondition")]
public class PlayAudio : IExectuableMeta, IObjectiveMeta
{
	public AudioContainer VoiceOver; //Field offset: 0x10
	public AudioChannelType AudioChannel; //Field offset: 0x18
	public SoundEventType SoundEventType; //Field offset: 0x1C

	public PlayAudio() { }

	public override void Execute(IObjectiveContextProvider objectiveContext, IEventOwner owner, IGameDependenciesProvider deps) { }

}

