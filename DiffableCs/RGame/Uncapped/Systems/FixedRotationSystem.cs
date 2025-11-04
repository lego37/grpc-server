namespace Uncapped.Systems;

public class FixedRotationSystem : IGameplaySystem, IUpdateGameSystem
{
	private List<FixedRotationComponent> _buildingRotationComponentBuffer; //Field offset: 0x10

	public FixedRotationSystem(IGameDependenciesProvider deps) { }

	private void Add(FixedRotationComponent component) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	public override void Update() { }

}

