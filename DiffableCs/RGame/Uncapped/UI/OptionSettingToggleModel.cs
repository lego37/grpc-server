namespace Uncapped.UI;

public abstract class OptionSettingToggleModel : OptionSettingModel<Boolean>
{
	internal sealed class ToggleOptionChangedCallback : MulticastDelegate
	{

		public ToggleOptionChangedCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(bool isChecked, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(bool isChecked) { }

	}

	[CompilerGenerated]
	private bool <OptionToggleSavedValue>k__BackingField; //Field offset: 0x18
	public ToggleOptionChangedCallback ToggleOptionChanged; //Field offset: 0x20

	public bool OptionToggleSavedValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected OptionSettingToggleModel() { }

	[CompilerGenerated]
	public bool get_OptionToggleSavedValue() { }

	[CompilerGenerated]
	public void set_OptionToggleSavedValue(bool value) { }

}

