namespace Uncapped;

[CreateAssetMenu(fileName = "SetupAbility", menuName = "Scriptable Objects/Abilities/Setup")]
public sealed class SetupAbilityDefinition : AbilityDefinition
{
	[SerializeField]
	private float _setupTime; //Field offset: 0x48
	[SerializeField]
	private IntKey<Modifier>[] _addModifiersInstant; //Field offset: 0x50
	[SerializeField]
	private IntKey<Modifier>[] _addModifiersComplete; //Field offset: 0x58
	[SerializeField]
	private IntKey<Modifier>[] _removeModifiersInstant; //Field offset: 0x60
	[SerializeField]
	private IntKey<Modifier>[] _removeModifiersComplete; //Field offset: 0x68

	public IntKey<Modifier>[] AddModifiersComplete
	{
		 get { } //Length: 5
	}

	public IntKey<Modifier>[] AddModifiersInstant
	{
		 get { } //Length: 5
	}

	public IntKey<Modifier>[] RemoveModifiersComplete
	{
		 get { } //Length: 5
	}

	public IntKey<Modifier>[] RemoveModifiersInstant
	{
		 get { } //Length: 5
	}

	public float SetupTime
	{
		 get { } //Length: 6
	}

	public SetupAbilityDefinition() { }

	public IntKey<Modifier>[] get_AddModifiersComplete() { }

	public IntKey<Modifier>[] get_AddModifiersInstant() { }

	public IntKey<Modifier>[] get_RemoveModifiersComplete() { }

	public IntKey<Modifier>[] get_RemoveModifiersInstant() { }

	public float get_SetupTime() { }

	public virtual AbilityConfig ToProto() { }

}

