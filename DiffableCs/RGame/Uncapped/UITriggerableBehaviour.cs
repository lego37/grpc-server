namespace Uncapped;

public class UITriggerableBehaviour : MonoEventProvider
{
	public bool IsToggle; //Field offset: 0x30
	[SerializeField]
	[SerializeReference]
	private UITween _tween; //Field offset: 0x38
	private UITweenComponent _tweencom; //Field offset: 0x40

	public UITriggerableBehaviour() { }

	public void OnTrigger() { }

	public void OnTriggerBackwards() { }

}

