namespace Uncapped.UI;

[RequireComponent(typeof(Selectable))]
public class SelectableBindReceiver : UIObject
{
	private BaseEventData _baseEventData; //Field offset: 0x38
	private bool _isSelected; //Field offset: 0x40

	private BaseEventData BaseEventData
	{
		private get { } //Length: 316
	}

	[Tooltip("Exposed for editor preview debugging. This value will not be saved")]
	public bool IsSelected
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public SelectableBindReceiver() { }

	private BaseEventData get_BaseEventData() { }

	public bool get_IsSelected() { }

	protected void OnEnable() { }

	public void set_IsSelected(bool value) { }

	private void UpdateSelectedState() { }

}

