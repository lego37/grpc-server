namespace Uncapped;

[CreateAssetMenu(fileName = "ModifierDefinition", menuName = "Scriptable Objects/Modifier Definition", order = 1)]
public class ModifierDefinition : ScriptableObject
{
	[SerializeField]
	private GameAttributeModifier[] _modifiers; //Field offset: 0x18
	[SerializeField]
	private IntKey<EntityLabel>[] _applyLabels; //Field offset: 0x20
	[SerializeField]
	private IntKey<EntityLabel>[] _removeLabels; //Field offset: 0x28
	[SerializeField]
	private IntKey<PresentationLabel> _presentationLabel; //Field offset: 0x30

	public IntKey<EntityLabel>[] ApplyLabels
	{
		 get { } //Length: 5
	}

	public GameAttributeModifier[] Modifiers
	{
		 get { } //Length: 5
	}

	public IntKey<PresentationLabel> PresentationLabel
	{
		 get { } //Length: 4
	}

	public IntKey<EntityLabel>[] RemoveLabels
	{
		 get { } //Length: 5
	}

	public ModifierDefinition() { }

	public IntKey<EntityLabel>[] get_ApplyLabels() { }

	public GameAttributeModifier[] get_Modifiers() { }

	public IntKey<PresentationLabel> get_PresentationLabel() { }

	public IntKey<EntityLabel>[] get_RemoveLabels() { }

}

