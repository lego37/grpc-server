namespace SpriteShadersUltimate;

public class InteractiveWindSSU : InstancerSSU
{
	private static Material defaultMaterial; //Field offset: 0x0
	[Tooltip("How much physical interaction bends the sprite.")]
	public float rotationFactor; //Field offset: 0x28
	[Tooltip("How fast physical interaction bending fades in.")]
	public float bendInSpeed; //Field offset: 0x2C
	[Tooltip("How fast physical interaction bending fades out.")]
	public float bendOutSpeed; //Field offset: 0x30
	[Tooltip("If disabled the sprite will only bend during active movement.")]
	public bool stayBent; //Field offset: 0x34
	[Tooltip("The minimum speed of the interacting object to trigger bending.")]
	public float minBendSpeed; //Field offset: 0x38
	[Tooltip("Swaps the material with the default sprite material while inactive.")]
	public bool hyperPerformanceMode; //Field offset: 0x3C
	[Tooltip("Adds a tiny little offset to the Z position on start.\nTo prevent random resorting of render order.")]
	public bool randomOffsetZ; //Field offset: 0x3D
	[Tooltip("Define a material to switch to while inactive.")]
	public bool customMaterial; //Field offset: 0x3E
	[Tooltip("The shader used for the default sprite material.")]
	public string inactiveShader; //Field offset: 0x40
	[Tooltip("The material used when inactive.")]
	public Material inactiveMaterial; //Field offset: 0x48
	[Tooltip("Slightly changes 'Wiggle Frequency', to desync the wiggle shaders of multiple sprites.")]
	public bool randomizeWiggle; //Field offset: 0x50
	[Tooltip("The editor-side script set's the layer to 'Ignore Raycast' to fix potential issues. Enable this to disable that and set the layer to a different one.")]
	public bool allowCustomLayer; //Field offset: 0x51
	private HashSet<Collider2D> collidersInside; //Field offset: 0x58
	private BoxCollider2D boxCollider; //Field offset: 0x60
	private float currentBending; //Field offset: 0x68
	private float currentRotationDirection; //Field offset: 0x6C
	private bool isActive; //Field offset: 0x70
	private bool newDirection; //Field offset: 0x71
	private float lastPosition; //Field offset: 0x74
	private float lastBend; //Field offset: 0x78
	private float currentBendTarget; //Field offset: 0x7C
	private bool bentInLastFrame; //Field offset: 0x80
	private SpriteRenderer sr; //Field offset: 0x88
	private int rotationId; //Field offset: 0x90

	public InteractiveWindSSU() { }

	public static void DefaultCollider(BoxCollider2D box) { }

	private void FixedUpdate() { }

	private void OnTriggerEnter2D(Collider2D collision) { }

	private void OnTriggerExit2D(Collider2D collision) { }

	private void Start() { }

	public void UpdateShader() { }

}

