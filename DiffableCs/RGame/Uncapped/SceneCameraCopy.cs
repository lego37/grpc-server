namespace Uncapped;

public class SceneCameraCopy : CustomPass
{
	[SerializeField]
	private RTHandle _sceneRenderingResult; //Field offset: 0x90
	public HDCameraUI UiCamera; //Field offset: 0x98

	public SceneCameraCopy() { }

	protected virtual void Cleanup() { }

	protected virtual void Execute(CustomPassContext ctx) { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

