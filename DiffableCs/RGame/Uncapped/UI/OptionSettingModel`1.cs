namespace Uncapped.UI;

public abstract class OptionSettingModel : OptionSettingModel
{

	protected OptionSettingModel`1() { }

	public abstract void ApplyChange(T parameter) { }

	public virtual void ApplyChange(object parameter) { }

}

