namespace Uncapped.UI;

public class AbilityVM : ViewModel<AbilityModel>
{
	private Sprite _icon; //Field offset: 0x58
	private LocalizedString _name; //Field offset: 0x60
	private LocalizedString _description; //Field offset: 0x68
	private bool _hasAbility; //Field offset: 0x70

	public private LocalizedString Description
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public private bool HasAbility
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private Sprite Icon
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private LocalizedString Name
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public AbilityVM() { }

	public LocalizedString get_Description() { }

	public bool get_HasAbility() { }

	public Sprite get_Icon() { }

	public LocalizedString get_Name() { }

	protected virtual void RefreshViewModel() { }

	private void set_Description(LocalizedString value) { }

	private void set_HasAbility(bool value) { }

	private void set_Icon(Sprite value) { }

	private void set_Name(LocalizedString value) { }

}

