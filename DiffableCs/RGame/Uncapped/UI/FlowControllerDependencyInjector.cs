namespace Uncapped.UI;

[RequireComponent(typeof(FlowController))]
public class FlowControllerDependencyInjector : MonoBehaviour, IInjectMenuDependencies
{

	public FlowControllerDependencyInjector() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

}

