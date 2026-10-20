namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class FindAbilityButton : Unit
{
	[CompilerGenerated]
	private ValueInput <Ability>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private ValueOutput <AbilityButtonAction>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ValueOutput <UITransform>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlOutput <Exit>k__BackingField; //Field offset: 0xB0
	private AbilityButtonAction _abilityButton; //Field offset: 0xB8

	public private ValueInput Ability
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput AbilityButtonAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlInput Enter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlOutput Exit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueOutput UITransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public FindAbilityButton() { }

	[CompilerGenerated]
	private ControlOutput <Definition>b__21_0(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_Ability() { }

	[CompilerGenerated]
	public ValueOutput get_AbilityButtonAction() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	public ControlOutput get_Exit() { }

	[CompilerGenerated]
	public ValueOutput get_UITransform() { }

	private AbilityButtonAction GetAbilityButtonAction(Flow flow) { }

	private RectTransform GetUITransform(Flow flow) { }

	[CompilerGenerated]
	private void set_Ability(ValueInput value) { }

	[CompilerGenerated]
	private void set_AbilityButtonAction(ValueOutput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

	[CompilerGenerated]
	private void set_Exit(ControlOutput value) { }

	[CompilerGenerated]
	private void set_UITransform(ValueOutput value) { }

}

