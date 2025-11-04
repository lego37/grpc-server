namespace Uncapped;

public class AudioCollision : MonoBehaviour, IInjectGameDependencies
{
	[FormerlySerializedAs("collisionSound")]
	[SerializeField]
	private AudioContainer _collisionSound; //Field offset: 0x20
	private float _impact; //Field offset: 0x28
	[FormerlySerializedAs("impactThreshold")]
	[SerializeField]
	private float _impactThreshold; //Field offset: 0x2C
	private IAudioManager _audioManager; //Field offset: 0x30

	public AudioCollision() { }

	protected void OnCollisionEnter(Collision collision) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

