namespace Uncapped;

[CreateAssetMenu(fileName = "StatusEffectDefinition", menuName = "Scriptable Objects/Status Effect Definition", order = 1)]
public class StatusEffectDefinition : ScriptableObject
{
	[SerializeField]
	private float _lifetime; //Field offset: 0x18
	[SerializeField]
	private bool _interruptOnAttack; //Field offset: 0x1C
	[SerializeField]
	private IntKey<Modifier>[] _modifiers; //Field offset: 0x20

	public bool InterruptOnAttack
	{
		 get { } //Length: 5
	}

	public float Lifetime
	{
		 get { } //Length: 6
	}

	public IntKey<Modifier>[] Modifiers
	{
		 get { } //Length: 5
	}

	public StatusEffectDefinition() { }

	public bool get_InterruptOnAttack() { }

	public float get_Lifetime() { }

	public IntKey<Modifier>[] get_Modifiers() { }

}

