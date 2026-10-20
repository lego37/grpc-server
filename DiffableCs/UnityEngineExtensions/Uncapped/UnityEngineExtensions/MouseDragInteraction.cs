namespace Uncapped.UnityEngineExtensions;

public class MouseDragInteraction : IInputInteraction
{

	private static MouseDragInteraction() { }

	public MouseDragInteraction() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Init() { }

	public override void Process(ref InputInteractionContext context) { }

	public override void Reset() { }

}

