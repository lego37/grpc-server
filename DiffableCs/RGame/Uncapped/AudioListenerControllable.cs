namespace Uncapped;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioListener))]
public class AudioListenerControllable : Controllable<AudioListenerControlContext>
{

	public AudioListenerControllable() { }

	protected virtual void RefreshContext(AudioListenerControlContext context) { }

}

