namespace UnityEngine.Rendering.HighDefinition;

internal interface IFrameSettingsHistoryContainer : IDebugData
{

	public FrameSettings frameSettings
	{
		 get { } //Length: 0
	}

	public FrameSettingsHistory frameSettingsHistory
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public FrameSettingsOverrideMask frameSettingsMask
	{
		 get { } //Length: 0
	}

	public bool hasCustomFrameSettings
	{
		 get { } //Length: 0
	}

	public string panelName
	{
		 get { } //Length: 0
	}

	public FrameSettings get_frameSettings() { }

	public FrameSettingsHistory get_frameSettingsHistory() { }

	public FrameSettingsOverrideMask get_frameSettingsMask() { }

	public bool get_hasCustomFrameSettings() { }

	public string get_panelName() { }

	public void set_frameSettingsHistory(FrameSettingsHistory value) { }

}

