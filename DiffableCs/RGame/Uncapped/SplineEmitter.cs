namespace Uncapped;

public class SplineEmitter : AmbientEmitter, IDisposable
{
	public SplineContainer SplineContainer; //Field offset: 0x30
	private NativeSpline _nativeSpline; //Field offset: 0x38
	private bool _nativeSplineDisposed; //Field offset: 0x80
	private Dictionary<Vector3, Vector3> _worldPositionToSplinePosition; //Field offset: 0x88
	private Camera _camera; //Field offset: 0x90
	private Transform _targetTransform; //Field offset: 0x98
	private Ray _ray; //Field offset: 0xA0
	public GameObject SFXGameObject; //Field offset: 0xB8

	public SplineEmitter() { }

	protected void Awake() { }

	public virtual void CleanUp() { }

	public override void Dispose() { }

	public virtual Transform GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	public virtual void Init(Camera camera) { }

	protected void OnDestroy() { }

	public void TryDispose() { }

	protected void Update() { }

}

