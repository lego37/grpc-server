namespace Uncapped;

public interface IAudioSourcePool
{

	public PoolObject<AudioSource> Take() { }

}

