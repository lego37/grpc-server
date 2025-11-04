namespace Drawing;

public abstract class MonoBehaviourGizmos : MonoBehaviour, IDrawGizmos
{

	public MonoBehaviourGizmos() { }

	public override void DrawGizmos() { }

	private void OnDrawGizmos() { }

}

