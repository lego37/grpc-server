namespace Uncapped;

public abstract class SelectButton : UISelectBehaviour<T>
{
	public Sprite Selected; //Field offset: 0x0
	public Sprite Deselected; //Field offset: 0x0
	[SerializeReference]
	public UITween[] SelectedTween; //Field offset: 0x0
	private Image _targetGraphic; //Field offset: 0x0
	private RectTransform _localRect; //Field offset: 0x0
	private Int32[] _tweenRequestIds; //Field offset: 0x0

	protected SelectButton`1() { }

	protected void Awake() { }

	protected virtual void OnDeselected() { }

	protected virtual void OnSelected() { }

}

