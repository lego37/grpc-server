//Type is in global namespace

public class InteractiveSquishSSU : MonoBehaviour
{
	[Header("Settings:")]
	public float squishSpeed; //Field offset: 0x20
	public bool staySquished; //Field offset: 0x24
	public float squishDuration; //Field offset: 0x28
	private Material mat; //Field offset: 0x30
	private float currentSquish; //Field offset: 0x38
	private float lastTriggerStayTime; //Field offset: 0x3C

	public InteractiveSquishSSU() { }

	private void OnTriggerEnter2D(Collider2D collision) { }

	private void OnTriggerStay2D(Collider2D collision) { }

	private void Start() { }

	private void Update() { }

	private void UpdateSquish() { }

}

