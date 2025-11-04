namespace Uncapped.UI;

public class UnitTraitsVM : ViewModel<UnitModel>, IInjectMenuDependencies
{
	[SerializeField]
	private EnumFlagsToConcatenatedStringTransformer _domainTraitsToUnitTypeTransformer; //Field offset: 0x58
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x60
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x68
	private IntKey<UnitType> _unitType; //Field offset: 0x70
	private UnitTrait _nonDomainTraits; //Field offset: 0x74
	private UnitTrait _domain; //Field offset: 0x78
	private UnitTrait _targetDomainTraits; //Field offset: 0x7C
	private LocalizedString _description; //Field offset: 0x80
	private LocalizedString _unitName; //Field offset: 0x88
	private string _unitTypeFormattedString; //Field offset: 0x90

	public private LocalizedString Description
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private UnitTrait Domain
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private UnitTrait NonDomainTraits
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private UnitTrait TargetDomains
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private LocalizedString UnitName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private IntKey<UnitType> UnitType
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private string UnitTypeFormattedString
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public UnitTraitsVM() { }

	public LocalizedString get_Description() { }

	public UnitTrait get_Domain() { }

	public UnitTrait get_NonDomainTraits() { }

	public UnitTrait get_TargetDomains() { }

	public LocalizedString get_UnitName() { }

	public IntKey<UnitType> get_UnitType() { }

	public string get_UnitTypeFormattedString() { }

	protected virtual void RefreshViewModel() { }

	private void set_Description(LocalizedString value) { }

	private void set_Domain(UnitTrait value) { }

	private void set_NonDomainTraits(UnitTrait value) { }

	private void set_TargetDomains(UnitTrait value) { }

	private void set_UnitName(LocalizedString value) { }

	private void set_UnitType(IntKey<UnitType> value) { }

	private void set_UnitTypeFormattedString(string value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

