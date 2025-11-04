namespace Uncapped;

public class MapExpansionActivation : MapEventOwner, IMapLocalArmyPerspective
{
	[SerializeField]
	private ArmySetupId _armyPosition; //Field offset: 0x38
	[SerializeField]
	private uint _expansionOrder; //Field offset: 0x3C
	[SerializeReference]
	private IUnitEventData _expansionActivationEvent; //Field offset: 0x40
	[SerializeReference]
	private IUnitEventData _resetEvent; //Field offset: 0x48

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.ArmyPosition
	{
		private get { } //Length: 4
	}

	public MapExpansionActivation() { }

	public void ExpansionActivated(uint expansionOrder) { }

	public virtual void Init(uint armyId) { }

	public virtual void Release() { }

	private void TriggerResetEvent() { }

	private override ArmySetupId Uncapped.IMapLocalArmyPerspective.get_ArmyPosition() { }

}

