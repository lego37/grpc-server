namespace Uncapped;

public abstract class AbilityDefinition : ScriptableObject
{
	protected bool _showSecondaryGroup; //Field offset: 0x18
	protected bool _showGroup; //Field offset: 0x19
	protected bool _showResourceCost; //Field offset: 0x1A
	protected bool _showPrerequisite; //Field offset: 0x1B
	protected bool _showCharges; //Field offset: 0x1C
	protected bool _delayable; //Field offset: 0x1D
	[FormerlySerializedAs("resourceCost")]
	[SerializeField]
	private ResourceCost _resourceCost; //Field offset: 0x20
	[FormerlySerializedAs("prerequisite")]
	[SerializeField]
	private Prerequisite _prerequisite; //Field offset: 0x28
	[SerializeField]
	private Charges _charges; //Field offset: 0x30
	[FormerlySerializedAs("group")]
	[SerializeField]
	private AbilityGroup _group; //Field offset: 0x38
	[SerializeField]
	private AbilityGroup _secondaryGroup; //Field offset: 0x40

	public Charges Charges
	{
		 get { } //Length: 5
	}

	public AbilityGroup Group
	{
		 get { } //Length: 5
	}

	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
	}

	public ResourceCost ResourceCost
	{
		 get { } //Length: 5
	}

	public AbilityGroup SecondaryGroup
	{
		 get { } //Length: 5
	}

	protected AbilityDefinition() { }

	public Charges get_Charges() { }

	public AbilityGroup get_Group() { }

	public Prerequisite get_Prerequisite() { }

	public ResourceCost get_ResourceCost() { }

	public AbilityGroup get_SecondaryGroup() { }

	public override AbilityConfig ToProto() { }

}

