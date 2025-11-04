namespace Uncapped.UI;

public class UnitStatVM : ViewModel<UnitModel>, IInjectMenuDependencies
{
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x58
	[SerializeReference]
	private IEntityConfigFieldValueCalculator _statCalculator; //Field offset: 0x60
	private float _statValue; //Field offset: 0x68

	public private float StatValue
	{
		 get { } //Length: 6
		private set { } //Length: 134
	}

	public UnitStatVM() { }

	public float get_StatValue() { }

	protected virtual void RefreshViewModel() { }

	private void set_StatValue(float value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

