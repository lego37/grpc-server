namespace Uncapped;

[CreateAssetMenu(fileName = "AbilityGroup", menuName = "Scriptable Objects/Abilities/Ability Group/Ability Group", order = -1)]
public class AbilityGroup : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <GetAllAbilityGroups>d__43 : IEnumerable<AbilityGroup>, IEnumerable, IEnumerator<AbilityGroup>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private AbilityGroup <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AbilityGroup <>4__this; //Field offset: 0x28

		private override AbilityGroup System.Collections.Generic.IEnumerator<Uncapped.AbilityGroup>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetAllAbilityGroups>d__43(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<AbilityGroup> System.Collections.Generic.IEnumerable<Uncapped.AbilityGroup>.GetEnumerator() { }

		[DebuggerHidden]
		private override AbilityGroup System.Collections.Generic.IEnumerator<Uncapped.AbilityGroup>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public string Name; //Field offset: 0x18
	private LocalizedString _localizedName; //Field offset: 0x20
	private LocalizedString _localizedDesc; //Field offset: 0x28
	[SerializeField]
	[Tooltip("ability visual style, all abilities that belong to this group will use this ")]
	private IntKey<AbilityPresentationElement> _abilityVisualAsset; //Field offset: 0x30
	[Tooltip("ability button style, all abilities that belong to this group will use this ")]
	public IntKey<ButtonElement> ButtonVisual; //Field offset: 0x34
	public AbilityGroupType AbilityGroupType; //Field offset: 0x38
	[Tooltip("When set to true, the ability can be 'repeatedly activated' by holding down the button/key-binding command which maps to it")]
	public bool IsRepeatable; //Field offset: 0x3C
	[Tooltip("Will look for caster with enough resources and only pick one caster that is the closest to targeted position")]
	public bool SmartCasting; //Field offset: 0x3D
	[Tooltip("Cursor to use while the ability is active. Leave unset if you don't want the cursor to be changed. Only works with activated abilities (target ground/unit).")]
	public IntKey<CursorElement> CursorOverride; //Field offset: 0x40
	[Tooltip("Context cursor when mouse over applicable unit.")]
	public IntKey<CursorElement> ContextHoverCursor; //Field offset: 0x44
	[Tooltip("Context cursor when mouse over invalid target.")]
	public IntKey<CursorElement> ContextHoverInvalidTargetCursor; //Field offset: 0x48
	[Tooltip("Type of effect used when the ability is casted via clicking on the minimap.")]
	public AlertType MinimapAlertType; //Field offset: 0x4C
	[Tooltip("Color to use when confirming an execute ability command was successfully cast")]
	public ConfirmationColor ConfirmationColor; //Field offset: 0x50
	[FormerlySerializedAs("CastType")]
	[SerializeField]
	[Tooltip("All abilities in this group will 'inherit' this cast type")]
	private AbilityCastType _castType; //Field offset: 0x54
	[SerializeField]
	private AbilityGroupUIVisibilityState _uiVisibilityState; //Field offset: 0x58
	[Tooltip("The following ping is cast if the player attempts to trigger this ability when they don't have enough resources.")]
	public IntKey<PingType> NotEnoughResourcePing; //Field offset: 0x5C
	[Tooltip("Whether or not the tooltip when mousing over ability should show details like tech requirements, cost, and units that can cast it (uncheck for super generic abilities like attack/patrol/hold position")]
	public bool ShowTooltipDetails; //Field offset: 0x60
	[Tooltip("Optional text used ingame ")]
	public LocalizedString InGameTooltipTag; //Field offset: 0x68

	public override AbilityCastType CastType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public LocalizedString LocalizedDescription
	{
		 get { } //Length: 424
	}

	public LocalizedString LocalizedName
	{
		 get { } //Length: 439
	}

	protected override bool ShowAbilityGroupType
	{
		 get { } //Length: 3
	}

	protected override bool ShowAbilityVisual
	{
		 get { } //Length: 3
	}

	protected override bool ShowCastType
	{
		 get { } //Length: 3
	}

	protected override bool ShowInGameTooltipTag
	{
		 get { } //Length: 3
	}

	protected override bool ShowName
	{
		 get { } //Length: 3
	}

	public AbilityGroupUIVisibilityState UIVisibilityState
	{
		 get { } //Length: 4
	}

	public AbilityGroup() { }

	[CompilerGenerated]
	private bool <IsActiveAbilityGroup>b__41_0(ActiveAbilityGroup activeAbilityGroup) { }

	public override AbilityCastType get_CastType() { }

	public LocalizedString get_LocalizedDescription() { }

	public LocalizedString get_LocalizedName() { }

	protected override bool get_ShowAbilityGroupType() { }

	protected override bool get_ShowAbilityVisual() { }

	protected override bool get_ShowCastType() { }

	protected override bool get_ShowInGameTooltipTag() { }

	protected override bool get_ShowName() { }

	public AbilityGroupUIVisibilityState get_UIVisibilityState() { }

	public override IntKey<AbilityPresentationElement> GetAbilityVisual() { }

	public override AbilityGroup GetActiveAbilityGroup(TEnumerable unitSelection, Simulation simulation) { }

	[IteratorStateMachine(typeof(<GetAllAbilityGroups>d__43))]
	public override IEnumerable<AbilityGroup> GetAllAbilityGroups() { }

	public bool IsActiveAbilityGroup() { }

	public bool OnlyActivateByHotKey() { }

	public IntKey<ButtonElement> ResolveButtonStyleOverride() { }

	public override void set_CastType(AbilityCastType value) { }

	public bool ShouldDrawUI(bool interactable) { }

}

