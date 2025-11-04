namespace Uncapped.ObjectiveFramework;

public class WorldFocusContextValue : IContextValue
{
	public Transform Transform; //Field offset: 0x10
	public ConfirmationColor Color; //Field offset: 0x18
	public float Radius; //Field offset: 0x1C
	public AssetReference HoverObject; //Field offset: 0x20
	public float HeightOffset; //Field offset: 0x28
	public AssetReference AttackPreview; //Field offset: 0x30
	public AssetReference UIOnLocation; //Field offset: 0x38
	public bool UseObjectiveDescriptionAtUILocation; //Field offset: 0x40
	public LocalizedString AlternativeOnLocationText; //Field offset: 0x48

	public WorldFocusContextValue() { }

	public void Reset() { }

}

