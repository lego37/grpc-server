namespace Uncapped.UI;

public class BetterContentSizeFitter : ContentSizeFitter
{
	[SerializeField]
	private Vector2 _sizeMin; //Field offset: 0x38
	[SerializeField]
	private Vector2 _sizeMax; //Field offset: 0x40
	private RectTransform _rectTransform; //Field offset: 0x48

	private RectTransform RectTransform
	{
		private get { } //Length: 411
	}

	public BetterContentSizeFitter() { }

	private RectTransform get_RectTransform() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

