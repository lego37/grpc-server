namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof(Rigidbody))]
public class CardPopup2D : MonoBehaviour
{
	[SerializeField]
	private float rotationSpeed; //Field offset: 0x20
	[SerializeField]
	private float centeringSpeed; //Field offset: 0x24
	[SerializeField]
	private bool singleScene; //Field offset: 0x28
	private Rigidbody rbody; //Field offset: 0x30
	private bool isFalling; //Field offset: 0x38
	private Vector3 cardFallRotation; //Field offset: 0x3C
	private bool fallToZero; //Field offset: 0x48
	private float startZPos; //Field offset: 0x4C

	public CardPopup2D() { }

	public void CardEnter() { }

	public void CardFallAway(float fallRotation) { }

	private void Start() { }

	private void Update() { }

}

