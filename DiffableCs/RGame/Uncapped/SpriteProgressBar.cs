namespace Uncapped;

public class SpriteProgressBar : MonoBehaviour
{
	private const float ProgressSpriteZOffset = -0,001; //Field offset: 0x0
	public const float DefaultUnitProgressBarHeight = 0,225; //Field offset: 0x0
	[SerializeField]
	private SpriteRenderer _spriteRenderer; //Field offset: 0x20
	[SerializeField]
	private float _borderSize; //Field offset: 0x28
	[SerializeField]
	private Vector2 _size; //Field offset: 0x2C
	[Range(0, 1)]
	[SerializeField]
	private float _progress; //Field offset: 0x34
	[SerializeReference]
	public IFillBehaviour FillBehaviour; //Field offset: 0x38
	private float _width; //Field offset: 0x40
	private float _height; //Field offset: 0x44
	private Vector2 _defaultSize; //Field offset: 0x48

	public Vector2 DefaultSize
	{
		 get { } //Length: 19
	}

	public float Progress
	{
		 get { } //Length: 6
		 set { } //Length: 25
	}

	public Vector2 Size
	{
		 get { } //Length: 19
		 set { } //Length: 90
	}

	public SpriteProgressBar() { }

	protected void Awake() { }

	public Vector2 get_DefaultSize() { }

	public float get_Progress() { }

	public Vector2 get_Size() { }

	public void set_Progress(float value) { }

	public void set_Size(Vector2 value) { }

	public void UpdateColor(Color color) { }

	private void UpdateRootScale() { }

	private void UpdateSpriteTransforms() { }

}

