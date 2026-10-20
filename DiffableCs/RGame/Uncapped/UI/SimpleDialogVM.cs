namespace Uncapped.UI;

public class SimpleDialogVM : ViewModel<SimpleDialogModel>, IInjectMenuDependencies
{
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x58
	[SerializeField]
	private LocalizeStringEvent _body; //Field offset: 0x60
	[SerializeField]
	private LocalizeStringEvent _button1; //Field offset: 0x68
	[SerializeField]
	private LocalizeStringEvent _button2; //Field offset: 0x70
	[SerializeField]
	private LocalizeStringEvent _button3; //Field offset: 0x78
	private bool _button1Enabled; //Field offset: 0x80
	private bool _button2Enabled; //Field offset: 0x81
	private bool _button3Enabled; //Field offset: 0x82
	private IUIObjectPool _uiPool; //Field offset: 0x88

	public private bool Button1Enabled
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool Button2Enabled
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool Button3Enabled
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public SimpleDialogVM() { }

	public bool get_Button1Enabled() { }

	public bool get_Button2Enabled() { }

	public bool get_Button3Enabled() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnButton1Click() { }

	public void OnButton2Click() { }

	public void OnButton3Click() { }

	protected virtual void RefreshViewModel() { }

	private void set_Button1Enabled(bool value) { }

	private void set_Button2Enabled(bool value) { }

	private void set_Button3Enabled(bool value) { }

}

