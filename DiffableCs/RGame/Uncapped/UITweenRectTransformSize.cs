namespace Uncapped;

public class UITweenRectTransformSize : UITween
{
	[SerializeField]
	private RectTransform _rect; //Field offset: 0x20
	[SerializeField]
	private UITweenDataVector2 _tweenData; //Field offset: 0x28
	private Vector2 _orignalSize; //Field offset: 0x30
	private DOGetter<Vector2> _getter; //Field offset: 0x38
	private DOSetter<Vector2> _setter; //Field offset: 0x40

	public UITweenRectTransformSize() { }

	public virtual Tween DoTween() { }

	private Vector2 GetSize() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetSize(Vector2 size) { }

}

