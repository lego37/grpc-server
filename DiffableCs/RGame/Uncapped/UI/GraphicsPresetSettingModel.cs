namespace Uncapped.UI;

public class GraphicsPresetSettingModel : OptionSettingEnumModel
{
	private GraphicsPreset _currentPreset; //Field offset: 0x28

	public GraphicsPresetSettingModel() { }

	public virtual void ApplyChange(int parameter) { }

	public virtual void CreateModel() { }

	public virtual void LoadSetting() { }

	private void OnPresetRelatedVariableChange(Variable _) { }

	public void RefreshPresetDisplayValue(RefreshPresetDisplaySignal signal) { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

