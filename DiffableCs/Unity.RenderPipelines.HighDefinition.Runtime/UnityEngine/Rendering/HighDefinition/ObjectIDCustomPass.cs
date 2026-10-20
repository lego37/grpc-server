namespace UnityEngine.Rendering.HighDefinition;

public class ObjectIDCustomPass : DrawRenderersCustomPass
{
	private static readonly int k_ObjectColor; //Field offset: 0x0

	private static ObjectIDCustomPass() { }

	public ObjectIDCustomPass() { }

	public override void AssignObjectIDs() { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

