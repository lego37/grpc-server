namespace Uncapped;

[CreateAssetMenu(fileName = "BuildPanel", menuName = "Scriptable Objects/Command Panels/Ability Panel")]
public class UnitAbilityPanel : ScriptableObject, IAbilityGrid
{
	internal enum Slot
	{
		Invalid = -1,
		TriggerUnitAbility1 = 0,
		TriggerUnitAbility2 = 1,
		TriggerUnitAbility3 = 2,
		TriggerUnitAbility4 = 3,
		Attack = 4,
		HoldPosition = 5,
	}

	public const int NumSlots = 6; //Field offset: 0x0
	[HideInInspector]
	public AbilityGroup[] MappedSlots; //Field offset: 0x18
	[SerializeField]
	private AbilityGroup _attack; //Field offset: 0x20
	[SerializeField]
	private AbilityGroup _holdPosition; //Field offset: 0x28
	[SerializeField]
	[Space(20)]
	private AbilityButton _triggerAbility1Button; //Field offset: 0x30
	[SerializeField]
	private AbilityButton _triggerAbility2Button; //Field offset: 0x34
	[SerializeField]
	private AbilityButton _triggerAbility3Button; //Field offset: 0x38
	[SerializeField]
	private AbilityButton _triggerAbility4Button; //Field offset: 0x3C
	[SerializeField]
	private AbilityButton _attackButton; //Field offset: 0x40
	[SerializeField]
	private AbilityButton _holdPositionButton; //Field offset: 0x44

	public UnitAbilityPanel() { }

	protected void Awake() { }

	private Slot ButtonToSlot(AbilityButton button) { }

	public AbilityGroup GetAbilityGroup(Slot slot) { }

	public override AbilityGroup GetAbilityGroup(AbilityButton button) { }

	public override bool IsValidButton(AbilityButton button) { }

	protected void OnValidate() { }

	private void RemapGeneralSlots() { }

	public void SetUnitAbility(AbilityGroup abilityGroup, Slot abilitySlot) { }

	private AbilityButton SlotToButton(Slot slot) { }

}

