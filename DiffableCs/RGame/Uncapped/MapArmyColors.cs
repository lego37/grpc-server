namespace Uncapped;

public class MapArmyColors : MonoBehaviour, IMapLocalArmyPerspective
{
	private struct LightCollection
	{
		public string ShaderColorPropertyName; //Field offset: 0x0
		public Light[] Lights; //Field offset: 0x8

	}

	[SerializeField]
	private ArmySetupId _armyPosition; //Field offset: 0x20
	[SerializeField]
	private Renderer[] _renderers; //Field offset: 0x28
	[SerializeField]
	private LightCollection[] _lightCollections; //Field offset: 0x30
	[SerializeField]
	private VisualEffect[] _visualEffects; //Field offset: 0x38

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.ArmyPosition
	{
		private get { } //Length: 4
	}

	public MapArmyColors() { }

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.get_ArmyPosition() { }

	public void UpdateArmyColors(CosmeticArmyColors armyColors) { }

	private void UpdateLights(CosmeticArmyColors armyColors) { }

	private void UpdateRenderers(CosmeticArmyColors armyColors) { }

	private void UpdateVisualEffects(CosmeticArmyColors armyColors) { }

}

