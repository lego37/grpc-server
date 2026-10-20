namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIParticleSystem")]
[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer), typeof(ParticleSystem))]
public class UIParticleSystem : MaskableGraphic
{
	[Tooltip("Having this enabled run the system in LateUpdate rather than in Update making it faster but less precise (more clunky)")]
	public bool fixedTime; //Field offset: 0xE0
	[Tooltip("Enables 3d rotation for the particles")]
	public bool use3dRotation; //Field offset: 0xE1
	private Transform _transform; //Field offset: 0xE8
	private ParticleSystem pSystem; //Field offset: 0xF0
	private Particle[] particles; //Field offset: 0xF8
	private UIVertex[] _quad; //Field offset: 0x100
	private Vector4 imageUV; //Field offset: 0x108
	private TextureSheetAnimationModule textureSheetAnimation; //Field offset: 0x118
	private int textureSheetAnimationFrames; //Field offset: 0x120
	private Vector2 textureSheetAnimationFrameSize; //Field offset: 0x124
	private ParticleSystemRenderer pRenderer; //Field offset: 0x130
	private bool isInitialised; //Field offset: 0x138
	private Material currentMaterial; //Field offset: 0x140
	private Texture currentTexture; //Field offset: 0x148
	private MainModule mainModule; //Field offset: 0x150

	public virtual Texture mainTexture
	{
		 get { } //Length: 8
	}

	public Particle[] Particles
	{
		 get { } //Length: 355
	}

	public UIParticleSystem() { }

	protected virtual void Awake() { }

	public virtual Texture get_mainTexture() { }

	public Particle[] get_Particles() { }

	protected bool Initialize() { }

	private void LateUpdate() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void PauseParticleEmission() { }

	public void StartParticleEmission() { }

	public void StopParticleEmission() { }

	private void Update() { }

}

