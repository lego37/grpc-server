namespace Uncapped.UI;

public class UnitModel : IObservableModel
{
	private ObservableValue<IntKey`1<UnitType>> _unitType; //Field offset: 0x10

	public IntKey<UnitType> UnitType
	{
		 get { } //Length: 65
		 set { } //Length: 86
	}

	public UnitModel(IntKey<UnitType> unitType) { }

	public IntKey<UnitType> get_UnitType() { }

	public void set_UnitType(IntKey<UnitType> value) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

