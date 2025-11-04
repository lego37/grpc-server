namespace Uncapped;

public class SprayGroundCaster : PlayerGroundCaster
{
	private static readonly int SprayPreviewMode; //Field offset: 0x0
	private SignalRouter _signalRouter; //Field offset: 0x58
	private SpraySystem _spraySystem; //Field offset: 0x60
	private SpraySystemSettings _settings; //Field offset: 0x68
	private PoolObject<GameObject> _sprayPreviewTracker; //Field offset: 0x70
	private GameObject _sprayPreview; //Field offset: 0x80
	private DecalProjector _sprayPreviewDecal; //Field offset: 0x88
	private Material _sprayPreviewMaterial; //Field offset: 0x90
	private IGameObjectPool _gameObjectPool; //Field offset: 0x98

	private static SprayGroundCaster() { }

	public SprayGroundCaster(AbilityGroup abilityGroup, CursorManager cursorProvider, Simulation simulation, UnitManager unitManager, SignalRouter signalRouter, SpraySystem spraySystem, SpraySystemSettings settings, IGameObjectPool gameObjectPool) { }

	public virtual void Activate(bool queueCast, UnitSelectionSet selection, bool contextual, Perspective mapPerspective) { }

	public virtual void Deactivate() { }

	private void DestroyExistingPreview() { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly) { }

}

