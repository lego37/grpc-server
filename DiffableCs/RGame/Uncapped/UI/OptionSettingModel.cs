namespace Uncapped.UI;

public abstract class OptionSettingModel : IObservableModel
{
	public Action OptionSettingChanged; //Field offset: 0x10

	protected OptionSettingModel() { }

	public abstract void ApplyChange(object parameter) { }

	public abstract void CreateModel() { }

	public override void LoadSetting() { }

	public override void Observe(IModelObserver observer) { }

	public abstract void ResetSetting() { }

	public override void RevertSetting() { }

	public override void SubscribeRelatedEvents() { }

	public override void Unobserve(IModelObserver observer) { }

	public override void UnsubscribeRelatedEvents() { }

}

