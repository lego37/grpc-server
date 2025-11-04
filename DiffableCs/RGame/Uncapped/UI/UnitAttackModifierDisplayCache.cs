namespace Uncapped.UI;

public class UnitAttackModifierDisplayCache
{
	public class AttackModifierDisplayResult
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal AttackModifierDisplayResult <.cctor>b__24_0() { }

		}

		public static ObjectPool<AttackModifierDisplayResult> Pool; //Field offset: 0x0
		private static ListIterator<IntKey`1<EntityLabel>> EmptyEntityLabelIterator; //Field offset: 0x8
		[CompilerGenerated]
		private List<String> <RequirementTexts>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private List<String> <TooltipTexts>k__BackingField; //Field offset: 0x18
		public IntKey<AttackModifier> OriginalModifierKey; //Field offset: 0x20
		public AttributeModifierType DamageModifierType; //Field offset: 0x24
		public float DamageModifierValue; //Field offset: 0x28
		public LabelFilter TargetLabelFilter; //Field offset: 0x30
		private List<IntKey`1<EntityLabel>> _contextualRequirementExclusions; //Field offset: 0x38

		public ListIterator<IntKey`1<EntityLabel>> ContextualRequirementExclusions
		{
			 get { } //Length: 246
		}

		public private List<String> RequirementTexts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private List<String> TooltipTexts
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		private static AttackModifierDisplayResult() { }

		public AttackModifierDisplayResult() { }

		private static void ActionOnGet(AttackModifierDisplayResult displayResult) { }

		private static void ActionOnRelase(AttackModifierDisplayResult displayResult) { }

		public void AppendContextualRequirementExclusion(IntKey<EntityLabel> entityLabel) { }

		public ListIterator<IntKey`1<EntityLabel>> get_ContextualRequirementExclusions() { }

		[CompilerGenerated]
		public List<String> get_RequirementTexts() { }

		[CompilerGenerated]
		public List<String> get_TooltipTexts() { }

		public void InitializeFromAttackModifier(AttackModifierConfig attackModifierConfig) { }

		public void InitializeFromAttackModifierDisplay(AttackModifierDisplayResult attackModifierDisplayResult) { }

		public void InitializeImplicitModifier(IReadOnlySparseSet targetRequiredLabels) { }

		[CompilerGenerated]
		private void set_RequirementTexts(List<String> value) { }

		[CompilerGenerated]
		private void set_TooltipTexts(List<String> value) { }

	}

	private class AttackModifierGroup
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal AttackModifierGroup <.cctor>b__19_0() { }

			internal void <.cctor>b__19_1(AttackModifierGroup group) { }

		}

		public static ObjectPool<AttackModifierGroup> Pool; //Field offset: 0x0
		private static ListIterator<AttackModifierDisplayResult> EmptySubModifierIterator; //Field offset: 0x8
		[CompilerGenerated]
		private AttackModifierDisplayResult <RootModifierDisplay>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private AttackModifierConfig <RootModifier>k__BackingField; //Field offset: 0x18
		private List<AttackModifierDisplayResult> _subModifierDisplays; //Field offset: 0x20

		public bool HasSubModifiers
		{
			 get { } //Length: 9
		}

		public private AttackModifierConfig RootModifier
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private AttackModifierDisplayResult RootModifierDisplay
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public ListIterator<AttackModifierDisplayResult> SubModifierDisplays
		{
			 get { } //Length: 246
		}

		private static AttackModifierGroup() { }

		public AttackModifierGroup() { }

		public void AddSubModifier(AttackModifierDisplayResult subModifier) { }

		public bool get_HasSubModifiers() { }

		[CompilerGenerated]
		public AttackModifierConfig get_RootModifier() { }

		[CompilerGenerated]
		public AttackModifierDisplayResult get_RootModifierDisplay() { }

		public ListIterator<AttackModifierDisplayResult> get_SubModifierDisplays() { }

		public void InitializeWithRootModifier(AttackModifierConfig rootModifier) { }

		private void Release() { }

		[CompilerGenerated]
		private void set_RootModifier(AttackModifierConfig value) { }

		[CompilerGenerated]
		private void set_RootModifierDisplay(AttackModifierDisplayResult value) { }

	}

	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x10
	private DamageModifierDisplayConfig _damageModifierDisplayConfig; //Field offset: 0x18
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x20
	private Dictionary<IntKey`1<UnitType>, List`1<UnitAttackModifierModel>> _unitDisplayModels; //Field offset: 0x28

	public UnitAttackModifierDisplayCache() { }

	private void AppendDisplayTexts(AttackModifierDisplayResult displayResult, IDamageModifierTextDisplay[] displayTexts, IntKey<EntityLabel> entityLabel) { }

	private void AppendModifierRequirementExclusions(AttackModifierGroup attackModifierGroup, HashSet<IntKey`1<EntityLabel>> uniqueExcludedLabels, AttackModifierDisplayResult modifierDisplay) { }

	private void AppendModifierRequirementExclusions(List<AttackModifierGroup> attackModifierGroups) { }

	private void AppendTargetRequirementsDisplayTraits(AttackModifierDisplayResult displayResult, UnitTrait displayTraits) { }

	private bool AreValidSubModifierRequirementsForRoot(IReadOnlySparseSet subModifierRequiredTargetLabels, AttackModifierConfig rootAttackModifierCandidate) { }

	private List<UnitAttackModifierModel> CalculateDisplayModels(IntKey<UnitType> unitType) { }

	private void CreateAttackModifierDisplay(List<UnitAttackModifierModel> displayModels, EntityConfig entityConfig, AttackModifierDisplayResult displayResult, UnitTrait unitTraits, bool isRootModifier) { }

	private void CreateImplicitSubModifier(EntityConfig attackerEntityConfig, EntityConfig targetEntityConfig, List<AttackModifierGroup> attackModifierGroups) { }

	private void CreateImplicitSubModifiers(EntityConfig entityConfig, List<AttackModifierGroup> attackModifierGroups) { }

	private void CreateMultipleRowSingleRequirementAttackModifierDisplay(List<UnitAttackModifierModel> displayModels, EntityConfig entityConfig, AttackModifierDisplayResult attackModifier, bool isRootModifier, IDamageModifierDisplay modifierDisplay) { }

	private void CreateSingleRowMultipleRequirementAttackModifierDisplay(List<UnitAttackModifierModel> displayModels, EntityConfig entityConfig, AttackModifierDisplayResult attackModifier, bool isRootModifier) { }

	private void DisplayAttackModifier(List<UnitAttackModifierModel> displayModels, EntityConfig entityConfig, AttackModifierDisplayResult attackModifier, bool isRootModifier) { }

	private string FormatExclusions(List<Object> exclusions) { }

	public List<UnitAttackModifierModel> GetDisplayModels(IntKey<UnitType> unitType) { }

	private float GetModifiedDamage(EntityConfig entityConfig, AttackModifierDisplayResult attackModifier, float baseDamage) { }

	private void GroupSubModifiers(EntityConfig entityConfig, List<AttackModifierGroup> attackModifierGroups) { }

	public void Init(IMenuDependenciesProvider menuDependencies) { }

	private bool IsValidSubModifierForRoot(AttackModifierDisplayResult subAttackModifierCandidate, AttackModifierConfig rootAttackModifierCandidate) { }

	private void OnStaticGameDataUpdated(StaticGameData _) { }

	private void RemoveRedundantDisplayTraits(EntityConfig entityConfig, ref UnitTrait displayTraits) { }

	private bool TryGetSingleRequiredLabelModifierDisplay(AttackModifierDisplayResult attackModifier, out IDamageModifierDisplay modifierDisplay) { }

}

