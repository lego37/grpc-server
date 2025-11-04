namespace Doozy.Sandbox.Bindy;

[RequireComponent(typeof(RectTransform))]
public class RotateRectTransform : MonoBehaviour
{
	public float Speed; //Field offset: 0x20
	private RectTransform m_RectTransform; //Field offset: 0x28

	public RotateRectTransform() { }

	private void Awake() { }

	private void Update() { }

}

