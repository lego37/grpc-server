namespace Uncapped;

public class CastAbilityOnMapCondition : Condition
{
	public AbilityButton AbilityButton; //Field offset: 0x18
	public AbilityGroup Ability; //Field offset: 0x20
	public MapMarkerDef MapTarget; //Field offset: 0x28
	[SerializeReference]
	public CastAbilityOnMapTranformSearch Location; //Field offset: 0x30
	public float Radius; //Field offset: 0x38
	public bool ShowVisual; //Field offset: 0x3C
	public ConfirmationColor PreviewColor; //Field offset: 0x40
	public AssetReference HoverObject; //Field offset: 0x48
	public float HeightOffset; //Field offset: 0x50
	public AssetReference AttackPreview; //Field offset: 0x58
	[Tooltip("Synchronizes the UI text (on the map at the specified location) to the currently active objective description")]
	public bool UseObjectiveDescriptionAtUILocation; //Field offset: 0x60
	public AssetReference UIOnLocation; //Field offset: 0x68
	private CommandPanel _commandPanel; //Field offset: 0x70

	public CastAbilityOnMapCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private AbilityButtonAction FindButton(IGameDependenciesProvider dependenciesProvider) { }

	private Transform GetFocusTransform(EventContext context) { }

}

