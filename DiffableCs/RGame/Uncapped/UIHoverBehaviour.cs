namespace Uncapped;

public class UIHoverBehaviour : MonoEventProvider, IHoverBehaviour
{
	[SerializeField]
	[SerializeReference]
	private UITween _onHover; //Field offset: 0x30

	public UIHoverBehaviour() { }

	private override void Uncapped.IHoverBehaviour.OnHover() { }

}

