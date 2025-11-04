namespace Uncapped;

public class UITweenRectTransformScale : UITween
{
	[SerializeField]
	private RectTransform _rect; //Field offset: 0x20
	[SerializeField]
	private UITweenDataFloat _tweenData; //Field offset: 0x28
	private Vector3 _originalScale; //Field offset: 0x30
	private Vector3 _scaleTarget; //Field offset: 0x3C
	private DOGetter<Vector3> _getter; //Field offset: 0x48
	private DOSetter<Vector3> _setter; //Field offset: 0x50

	public UITweenRectTransformScale() { }

	public virtual Tween DoTween() { }

	private Vector3 GetLocalScale() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetLocalScale(Vector3 scale) { }

}

