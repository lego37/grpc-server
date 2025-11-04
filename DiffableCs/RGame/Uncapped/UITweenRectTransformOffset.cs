namespace Uncapped;

public class UITweenRectTransformOffset : UITween
{
	[SerializeField]
	private RectTransform _rect; //Field offset: 0x20
	[SerializeField]
	private UITweenDataVector3 _tweenData; //Field offset: 0x28
	private Vector3 _orignalPosition; //Field offset: 0x30
	private DOGetter<Vector3> _getter; //Field offset: 0x40
	private DOSetter<Vector3> _setter; //Field offset: 0x48

	public UITweenRectTransformOffset() { }

	public virtual Tween DoTween() { }

	private Vector3 GetLocalPosition() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetLocalPosition(Vector3 position) { }

}

