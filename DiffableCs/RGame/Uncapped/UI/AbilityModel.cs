namespace Uncapped.UI;

public class AbilityModel
{
	[CompilerGenerated]
	private AbilityGroup <AbilityGroup>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasAbility>k__BackingField; //Field offset: 0x18

	public private AbilityGroup AbilityGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private bool HasAbility
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AbilityModel(IntKey<Ability> abilityKey) { }

	public AbilityModel(AbilityGroup abilityGroup) { }

	[CompilerGenerated]
	public AbilityGroup get_AbilityGroup() { }

	[CompilerGenerated]
	public bool get_HasAbility() { }

	[CompilerGenerated]
	private void set_AbilityGroup(AbilityGroup value) { }

	[CompilerGenerated]
	private void set_HasAbility(bool value) { }

}

