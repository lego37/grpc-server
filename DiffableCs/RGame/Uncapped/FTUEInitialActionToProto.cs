namespace Uncapped;

public class FTUEInitialActionToProto : OverrideToProto<InitialUnitSetup, InputAction>
{
	public int TotalFundTimeInMin; //Field offset: 0x18

	public FTUEInitialActionToProto() { }

	protected virtual InputAction ToProto(InitialUnitSetup initialUnit) { }

}

