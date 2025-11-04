namespace Uncapped.UnityEngineExtensions;

public class MouseDragComposite : InputBindingComposite<Vector2>
{
	[InputControl(layout = "Button")]
	[UsedImplicitly]
	public int Button; //Field offset: 0x10
	[InputControl(layout = "Axis")]
	[UsedImplicitly]
	public int Axis1; //Field offset: 0x14
	[InputControl(layout = "Axis")]
	[UsedImplicitly]
	public int Axis2; //Field offset: 0x18

	private static MouseDragComposite() { }

	public MouseDragComposite() { }

	public virtual float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Init() { }

	public virtual Vector2 ReadValue(ref InputBindingCompositeContext context) { }

}

