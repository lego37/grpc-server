namespace Uncapped;

public sealed class AttackDefinition
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UInt32, IntKey`1<EntityLabel>> <>9__11_0; //Field offset: 0x8
		public static Func<UInt32, IntKey`1<EntityLabel>> <>9__11_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IntKey<EntityLabel> <CombineTargetPriorityFiltersIntoLabelFilter>b__11_0(uint i) { }

		internal IntKey<EntityLabel> <CombineTargetPriorityFiltersIntoLabelFilter>b__11_1(uint i) { }

	}

	public IntKey<TargetPriorityFilterType> TargetPriorityFiltersKey; //Field offset: 0x10
	public TargetAbilityConstraintDefinition TargetAbilityConstraint; //Field offset: 0x18
	public AttackAbilityUpgrade[] Upgrades; //Field offset: 0x20
	[Tooltip("If checked, the unit is allowed to move while attacking. The unit will continue to face the target while doing so")]
	public bool AllowWhileMoving; //Field offset: 0x28
	[FormerlySerializedAs("SplashDamageRadius")]
	public float DeprecatedToBeRemovedSplashDamageRadius; //Field offset: 0x2C
	[Tooltip("Destroy yourself upon successfully entering attack range")]
	public bool SelfDestruct; //Field offset: 0x30
	[Range(0, 3)]
	[Tooltip("The amount of time that has to expire (the 'warm up') before the attack happens")]
	public float WarmUpTime; //Field offset: 0x34
	[Range(0.2, 360)]
	[Tooltip("Controls the size of the arc in which firing is allowed (any unit in the firing cone/arc can be attacked).\nA value of 90º is a standard 'cone' shape. A value of 360º means the unit can attack in all directions without turning")]
	public float FiringArc; //Field offset: 0x38
	public ProjectileData ProjectileData; //Field offset: 0x40
	public WeaponData[] SecondaryWeaponData; //Field offset: 0x48

	public AttackDefinition() { }

	private LabelFilter CombineTargetPriorityFiltersIntoLabelFilter(IntKey<TargetPriorityFilterType> targetPriorityFilterKey) { }

	public AttackConfig ToProto() { }

}

