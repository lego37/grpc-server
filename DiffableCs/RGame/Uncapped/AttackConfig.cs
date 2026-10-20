namespace Uncapped;

public sealed class AttackConfig
{
	public TargetAbilityConstraintConfig TargetAbilityConstraint; //Field offset: 0x10
	public TargetPriorityFilterConfig TargetPriorityFilterConfig; //Field offset: 0x18
	public AttackAbilityUpgrade[] Upgrades; //Field offset: 0x20
	public bool AllowWhileMoving; //Field offset: 0x28
	public bool SelfDestruct; //Field offset: 0x29
	public float WarmUpTime; //Field offset: 0x2C
	public float FiringArc; //Field offset: 0x30
	public ProjectileData ProjectileData; //Field offset: 0x38
	public WeaponData[] SecondaryWeaponData; //Field offset: 0x40
	private StaticGameData _staticGameData; //Field offset: 0x48

	public bool CanAttack
	{
		 get { } //Length: 9
	}

	public AttackConfig() { }

	public static void ApplyAttackModifierToDamage(AttackModifierConfig attackModifierConfig, ref float additiveDamage, ref float multiplicativeDamage) { }

	public static void ApplyAttackModifierToDamage(AttributeModifierType modifierType, float modifierValue, ref float additiveDamage, ref float multiplicativeDamage) { }

	public bool CanTargetEntity(EntityConfig entityConfig) { }

	public void FromProto(AttackConfig attackConfig, StaticGameData staticGameData) { }

	public bool get_CanAttack() { }

	public static ValueTuple<Single, Single> GetDamageModifiersToLabel(StaticGameData staticGameData, IntKey<EntityLabel> singleLabel, AttackAbilityUpgrade[] attackAbilityUpgrades) { }

	public float GetDamageToLabel(IntKey<EntityLabel> singleLabel, float baseDamage) { }

	public static float GetModifiedDamage(float baseDamage, float additiveDamage, float multiplicativeDamage) { }

}

