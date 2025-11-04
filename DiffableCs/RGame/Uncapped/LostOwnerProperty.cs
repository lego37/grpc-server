namespace Uncapped;

[DisplayName("Lost Owner Release")]
public class LostOwnerProperty : IAudioProperty
{
	public LostOwnerReleaseBehaviour Behaviour; //Field offset: 0x10

	public LostOwnerProperty() { }

	private override void Uncapped.IAudioProperty.Apply(IEventOwner eventOwner) { }

}

