namespace Uncapped;

public struct MenuUIStateAudioPair
{
	public UI MenuUIStreamName; //Field offset: 0x0
	public IntKey<MenuUIStateLabel> MenuStateLabelIntKey; //Field offset: 0x4
	[SerializeReference]
	public IMenuUIStateCondition NextStateCondition; //Field offset: 0x8
	public AudioContainer MenuStateAudio; //Field offset: 0x10

}

