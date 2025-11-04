namespace Uncapped;

public class InitialActionToProto : BaseToProto<InitialUnitSetup, InputAction>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WorkerHardPoint, Hardpoint> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Hardpoint <ToProto>b__0_0(WorkerHardPoint spawnLoc) { }

	}


	public InitialActionToProto() { }

	protected virtual InputAction ToProto(InitialUnitSetup initialUnit) { }

}

