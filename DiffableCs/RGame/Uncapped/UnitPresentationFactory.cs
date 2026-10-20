namespace Uncapped;

public class UnitPresentationFactory
{
	private UnitPoolManager _unitPool; //Field offset: 0x10
	private IGameObjectPool _gameObjectPool; //Field offset: 0x18

	public UnitPresentationFactory() { }

	public void AbortPrewarm() { }

	public Unit CreateNewUnit(uint entityId, IReadOnlySimFrameComponentBuffers frameBuffers) { }

	public void Init(IGameDependenciesProvider deps, UnitPoolManager unitPool) { }

	public void PrewarmUnitPool(List<PrewarmInfo<Unit, IntKey`1<UnitType>, UnitPool>> unitAndProjectilePrewarmInfo, List<PrewarmInfo<GameObject, GameObject, ManagedLifecyclePool`1<GameObject>>> childPrefabsPrewarmInfo) { }

	public void ReleaseFromPool(Unit unit) { }

}

