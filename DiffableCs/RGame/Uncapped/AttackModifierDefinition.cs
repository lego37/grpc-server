namespace Uncapped;

[CreateAssetMenu(fileName = "AttackModifierDefinition", menuName = "Scriptable Objects/Attack Modifier Definition", order = 1)]
public class AttackModifierDefinition : ScriptableObject
{
	[SerializeField]
	private LabelFilter _attackFilter; //Field offset: 0x18
	[SerializeField]
	private LabelFilter _targetFilter; //Field offset: 0x20
	[SerializeField]
	private AttributeModifierType _damageModifierType; //Field offset: 0x28
	[SerializeField]
	private float _damageModifierValue; //Field offset: 0x2C

	public LabelFilter AttackFilter
	{
		 get { } //Length: 5
	}

	public AttributeModifierType DamageModifierType
	{
		 get { } //Length: 4
	}

	public float DamageModifierValue
	{
		 get { } //Length: 6
	}

	public LabelFilter TargetFilter
	{
		 get { } //Length: 5
	}

	public AttackModifierDefinition() { }

	public LabelFilter get_AttackFilter() { }

	public AttributeModifierType get_DamageModifierType() { }

	public float get_DamageModifierValue() { }

	public LabelFilter get_TargetFilter() { }

}

