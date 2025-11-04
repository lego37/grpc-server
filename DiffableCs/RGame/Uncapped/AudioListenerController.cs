namespace Uncapped;

public class AudioListenerController : MonoBehaviour, IController<AudioListenerControlContext>
{
	[Tooltip("Prioirty At Gaining Control of the main run time camera, lower number is more priority")]
	public int ListenerControlPrioirty; //Field offset: 0x20
	private AudioListenerControllable _listener; //Field offset: 0x28
	private AudioListenerControlContext _listenerContext; //Field offset: 0x30

	private override AudioListenerControlContext Uncapped.IController<Uncapped.AudioListenerControlContext>.Context
	{
		private get { } //Length: 5
	}

	public AudioListenerController() { }

	public void ReleaseControl() { }

	public void RequestControl(AudioListenerControllable listener) { }

	private override AudioListenerControlContext Uncapped.IController<Uncapped.AudioListenerControlContext>.get_Context() { }

}

