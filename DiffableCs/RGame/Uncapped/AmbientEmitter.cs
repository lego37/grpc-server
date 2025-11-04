namespace Uncapped;

public abstract class AmbientEmitter : MonoBehaviour, ITransformProvider
{
	[SerializeField]
	private AudioContainer _audioContainer; //Field offset: 0x20
	[SerializeField]
	private AudioOwner _audioOwner; //Field offset: 0x28

	public AudioContainer AudioContainer
	{
		 get { } //Length: 5
	}

	public AudioOwner AudioOwner
	{
		 get { } //Length: 5
	}

	protected AmbientEmitter() { }

	public override void CleanUp() { }

	public AudioContainer get_AudioContainer() { }

	public AudioOwner get_AudioOwner() { }

	public abstract Transform GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	public override void Init(Camera camera) { }

}

