namespace Uncapped;

public interface IUnitPlacementAbility
{

	public ResourceCost ResourceCost
	{
		 get { } //Length: 0
	}

	public float SupplyCost
	{
		 get { } //Length: 0
	}

	public UnitPlacementRules UnitPlacementRules
	{
		 get { } //Length: 0
	}

	public IntKey<UnitType> UnitType
	{
		 get { } //Length: 0
	}

	public ResourceCost get_ResourceCost() { }

	public float get_SupplyCost() { }

	public UnitPlacementRules get_UnitPlacementRules() { }

	public IntKey<UnitType> get_UnitType() { }

}

