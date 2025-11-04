namespace Uncapped.ObjectiveFramework;

public class TargetedPopupUIDependencies
{
	public IGameDependenciesProvider GameDependencies; //Field offset: 0x10
	public IMenuDependenciesProvider MenuDependencies; //Field offset: 0x18
	public Camera UICamera; //Field offset: 0x20
	public Canvas RootCanvas; //Field offset: 0x28
	public ObjectiveOwner Owner; //Field offset: 0x30

	public TargetedPopupUIDependencies() { }

}

