namespace MagicaCloth2;

public class TimeManager : IManager, IDisposable, IValid
{
	internal int simulationFrequency; //Field offset: 0x10
	internal int maxSimulationCountPerFrame; //Field offset: 0x14
	private bool isValid; //Field offset: 0x18
	[CompilerGenerated]
	private int <FixedUpdateCount>k__BackingField; //Field offset: 0x1C
	internal float GlobalTimeScale; //Field offset: 0x20
	[CompilerGenerated]
	private float <SimulationDeltaTime>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private float <MaxDeltaTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float4 <SimulationPower>k__BackingField; //Field offset: 0x2C

	internal int FixedUpdateCount
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal float MaxDeltaTime
	{
		[CompilerGenerated]
		internal get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	internal float SimulationDeltaTime
	{
		[CompilerGenerated]
		internal get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	internal float4 SimulationPower
	{
		[CompilerGenerated]
		internal get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public TimeManager() { }

	private void AfterFixedUpdate() { }

	private void AfterRenderring() { }

	public override void Dispose() { }

	public override void EnterdEditMode() { }

	internal void FrameUpdate() { }

	[CompilerGenerated]
	internal int get_FixedUpdateCount() { }

	[CompilerGenerated]
	internal float get_MaxDeltaTime() { }

	[CompilerGenerated]
	internal float get_SimulationDeltaTime() { }

	[CompilerGenerated]
	internal float4 get_SimulationPower() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	[CompilerGenerated]
	private void set_FixedUpdateCount(int value) { }

	[CompilerGenerated]
	private void set_MaxDeltaTime(float value) { }

	[CompilerGenerated]
	private void set_SimulationDeltaTime(float value) { }

	[CompilerGenerated]
	private void set_SimulationPower(float4 value) { }

}

