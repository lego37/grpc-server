namespace Uncapped;

public class UITweenTMPColorUsingTable : UITween
{
	[SerializeField]
	private TMP_Text _tmp; //Field offset: 0x20
	[SerializeReference]
	private UITweenDataColorUsingTable _tweenData; //Field offset: 0x28
	private Color _originalColor; //Field offset: 0x30
	private DOGetter<Color> _getter; //Field offset: 0x40
	private DOSetter<Color> _setter; //Field offset: 0x48

	public UITweenTMPColorUsingTable() { }

	public virtual Tween DoTween() { }

	private Color GetTMPColor() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

	private void SetTMPColor(Color color) { }

}

