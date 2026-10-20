namespace Uncapped;

public class UITweenImageColorUsingTable : UITween
{
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeReference]
	private UITweenDataColorUsingTable _tweenData; //Field offset: 0x28
	private Color _originalColor; //Field offset: 0x30
	private DOGetter<Color> _getter; //Field offset: 0x40
	private DOSetter<Color> _setter; //Field offset: 0x48

	public UITweenImageColorUsingTable() { }

	public virtual Tween DoTween() { }

	private Color GetImageColor() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetImageColor(Color color) { }

}

