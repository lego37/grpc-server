namespace Uncapped;

[DisplayName("Stop All Audio")]
public class StopAllAudioProperty : IAudioProperty
{

	public StopAllAudioProperty() { }

	public virtual string ToString() { }

	private override void Uncapped.IAudioProperty.Apply(IEventOwner eventOwner) { }

}

