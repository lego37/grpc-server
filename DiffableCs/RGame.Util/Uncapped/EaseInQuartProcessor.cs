namespace Uncapped;

public class EaseInQuartProcessor : InputProcessor<Vector2>
{
	public int Pow; //Field offset: 0x10
	public float Speed; //Field offset: 0x14

	public EaseInQuartProcessor() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Initialize() { }

	public virtual Vector2 Process(Vector2 value, InputControl control) { }

}

