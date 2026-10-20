namespace Uncapped;

public class AudioSourcePool : Pool<AudioSource>
{

	public AudioSourcePool() { }

	protected virtual AudioSource CreatePooledItem() { }

	protected virtual void OnDestroyPoolObject(AudioSource obj) { }

	protected virtual void OnReleasedToPool(AudioSource obj) { }

	protected virtual void OnTakeFromPool(AudioSource obj) { }

}

