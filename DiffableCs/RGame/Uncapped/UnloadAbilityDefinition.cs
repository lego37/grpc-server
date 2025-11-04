namespace Uncapped;

[CreateAssetMenu(fileName = "UnloadAbility", menuName = "Scriptable Objects/Abilities/Unload")]
public sealed class UnloadAbilityDefinition : AbilityDefinition
{
	[Range(0, 30)]
	[SerializeField]
	[Tooltip("Valid unload range")]
	private float _unloadRange; //Field offset: 0x48
	[Range(0, 10)]
	[SerializeField]
	[Tooltip("time between unload")]
	private float _unloadDelay; //Field offset: 0x4C

	public float UnloadDelay
	{
		 get { } //Length: 6
	}

	public float UnloadRange
	{
		 get { } //Length: 6
	}

	public UnloadAbilityDefinition() { }

	public float get_UnloadDelay() { }

	public float get_UnloadRange() { }

	public virtual AbilityConfig ToProto() { }

}

