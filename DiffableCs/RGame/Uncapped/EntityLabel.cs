namespace Uncapped;

public class EntityLabel : IntegerElement<EntityLabel, EntityLabelTable>
{
	[SerializeField]
	private string _name; //Field offset: 0x18
	[Tooltip("Show Damage Modifiers to this entity label in detailed unit information")]
	public bool ShowDmgMods; //Field offset: 0x20
	[SerializeReference]
	private IDamageModifierDisplay _modifierDisplay; //Field offset: 0x28

	public string Name
	{
		 get { } //Length: 5
	}

	public EntityLabel() { }

	public string get_Name() { }

	public virtual string GetName() { }

	public bool TryGetModifierDisplay(out IDamageModifierDisplay modifierDisplay) { }

}

