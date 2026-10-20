namespace MagicaCloth2;

public static class MagicaManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UpdateFunction <>9__32_0; //Field offset: 0x8
		public static UpdateFunction <>9__32_1; //Field offset: 0x10
		public static UpdateFunction <>9__32_2; //Field offset: 0x18
		public static UpdateFunction <>9__32_3; //Field offset: 0x20
		public static UpdateFunction <>9__32_4; //Field offset: 0x28
		public static UpdateFunction <>9__32_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <SetCustomGameLoop>b__32_0() { }

		internal void <SetCustomGameLoop>b__32_1() { }

		internal void <SetCustomGameLoop>b__32_2() { }

		internal void <SetCustomGameLoop>b__32_3() { }

		internal void <SetCustomGameLoop>b__32_4() { }

		internal void <SetCustomGameLoop>b__32_5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public string categoryName; //Field offset: 0x10
		public string systemName; //Field offset: 0x18

		public <>c__DisplayClass33_0() { }

		internal bool <AddPlayerLoop>b__0(PlayerLoopSystem s) { }

		internal bool <AddPlayerLoop>b__1(PlayerLoopSystem h) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public Type t; //Field offset: 0x10
		public Func<PlayerLoopSystem, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal bool <CheckRegist>b__0(PlayerLoopSystem x) { }

	}

	internal sealed class UpdateMethod : MulticastDelegate
	{

		public UpdateMethod(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	private static List<IManager> managers; //Field offset: 0x0
	public static UpdateMethod afterEarlyUpdateDelegate; //Field offset: 0x8
	public static UpdateMethod afterFixedUpdateDelegate; //Field offset: 0x10
	public static UpdateMethod afterUpdateDelegate; //Field offset: 0x18
	public static UpdateMethod afterLateUpdateDelegate; //Field offset: 0x20
	public static UpdateMethod afterDelayedDelegate; //Field offset: 0x28
	public static UpdateMethod afterRenderingDelegate; //Field offset: 0x30
	public static UpdateMethod defaultUpdateDelegate; //Field offset: 0x38
	private static bool isPlaying; //Field offset: 0x40
	public static Action OnPreSimulation; //Field offset: 0x48
	public static Action OnPostSimulation; //Field offset: 0x50

	public static TransformManager Bone
	{
		 get { } //Length: 219
	}

	public static ClothManager Cloth
	{
		 get { } //Length: 219
	}

	public static ColliderManager Collider
	{
		 get { } //Length: 219
	}

	public static RenderManager Render
	{
		 get { } //Length: 219
	}

	public static SimulationManager Simulation
	{
		 get { } //Length: 219
	}

	public static TeamManager Team
	{
		 get { } //Length: 219
	}

	public static TimeManager Time
	{
		 get { } //Length: 219
	}

	public static VirtualMeshManager VMesh
	{
		 get { } //Length: 219
	}

	public static WindManager Wind
	{
		 get { } //Length: 219
	}

	private static void AddPlayerLoop(PlayerLoopSystem method, ref PlayerLoopSystem playerLoop, string categoryName, string systemName, bool last = false) { }

	private static bool CheckRegist(ref PlayerLoopSystem playerLoop) { }

	private static void Dispose() { }

	public static TransformManager get_Bone() { }

	public static ClothManager get_Cloth() { }

	public static ColliderManager get_Collider() { }

	public static RenderManager get_Render() { }

	public static SimulationManager get_Simulation() { }

	public static TeamManager get_Team() { }

	public static TimeManager get_Time() { }

	public static VirtualMeshManager get_VMesh() { }

	public static WindManager get_Wind() { }

	public static float GetGlobalTimeScale() { }

	public static int GetMaxSimulationCountPerFrame() { }

	public static int GetSimulationFrequency() { }

	public static void InitCustomGameLoop() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Initialize() { }

	public static bool IsPlaying() { }

	private static void SetCustomGameLoop(ref PlayerLoopSystem playerLoop) { }

	public static void SetGlobalTimeScale(float timeScale) { }

	public static void SetMaxSimulationCountPerFrame(int count) { }

	public static void SetSimulationFrequency(int freq) { }

}

