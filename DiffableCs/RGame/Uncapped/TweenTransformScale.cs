namespace Uncapped;

public class TweenTransformScale : UITween
{
	[SerializeField]
	private Transform _transform; //Field offset: 0x20
	[SerializeField]
	private Vector3 _from; //Field offset: 0x28
	[SerializeField]
	private UITweenDataVector3 _tweenData; //Field offset: 0x38
	private DOGetter<Vector3> _getter; //Field offset: 0x40
	private DOSetter<Vector3> _setter; //Field offset: 0x48

	public TweenTransformScale() { }

	public virtual Tween DoTween() { }

	private Vector3 GetLocalScale() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetLocalScale(Vector3 scale) { }

}

