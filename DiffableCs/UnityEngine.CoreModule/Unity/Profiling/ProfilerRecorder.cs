namespace Unity.Profiling;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ProfilerRecorderDebugView))]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerRecorder.bindings.h")]
[UsedByNativeCode]
public struct ProfilerRecorder : IDisposable
{
	public enum ControlOptions
	{
		Start = 0,
		Stop = 1,
		Reset = 2,
		Release = 4,
		SetFilterToCurrentThread = 5,
		SetToCollectFromAllThreads = 6,
	}

	public enum CountOptions
	{
		Count = 0,
		MaxCount = 1,
	}

	internal const ProfilerRecorderOptions SharedRecorder = 128; //Field offset: 0x0
	internal ulong handle; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 174
	}

	public int Count
	{
		 get { } //Length: 171
	}

	public double CurrentValueAsDouble
	{
		 get { } //Length: 169
	}

	public bool IsRunning
	{
		 get { } //Length: 169
	}

	public long LastValue
	{
		 get { } //Length: 169
	}

	public double LastValueAsDouble
	{
		 get { } //Length: 169
	}

	public ProfilerMarkerDataUnit UnitType
	{
		 get { } //Length: 169
	}

	public bool Valid
	{
		 get { } //Length: 105
	}

	public ProfilerRecorder(ProfilerCategory category, Char* statName, int statNameLen, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	public ProfilerRecorder(ProfilerRecorderHandle statHandle, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	[BurstDiscard]
	private void CheckInitializedAndThrow() { }

	[BurstDiscard]
	private void CheckInitializedWithParamsAndThrow(ProfilerRecorderSample* dest) { }

	[NativeMethod(IsThreadSafe = True)]
	private static void Control(ProfilerRecorder handle, ControlOptions options) { }

	private static void Control_Injected(ref ProfilerRecorder handle, ControlOptions options) { }

	public int CopyTo(ProfilerRecorderSample* dest, int destSize, bool reset = false) { }

	[NativeMethod(IsThreadSafe = True)]
	private static int CopyTo_Pointer(ProfilerRecorder handle, ProfilerRecorderSample* outSamples, int outSamplesSize, bool reset) { }

	private static int CopyTo_Pointer_Injected(ref ProfilerRecorder handle, ProfilerRecorderSample* outSamples, int outSamplesSize, bool reset) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	private static ProfilerRecorder Create(ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options) { }

	private static void Create_Injected(ref ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options, out ProfilerRecorder ret) { }

	public override void Dispose() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public double get_CurrentValueAsDouble() { }

	public bool get_IsRunning() { }

	public long get_LastValue() { }

	public double get_LastValueAsDouble() { }

	public ProfilerMarkerDataUnit get_UnitType() { }

	public bool get_Valid() { }

	[NativeMethod(IsThreadSafe = True)]
	private static int GetCount(ProfilerRecorder handle, CountOptions countOptions) { }

	private static int GetCount_Injected(ref ProfilerRecorder handle, CountOptions countOptions) { }

	[NativeMethod(IsThreadSafe = True)]
	private static double GetCurrentValueAsDouble(ProfilerRecorder handle) { }

	private static double GetCurrentValueAsDouble_Injected(ref ProfilerRecorder handle) { }

	[NativeMethod(IsThreadSafe = True)]
	private static long GetLastValue(ProfilerRecorder handle) { }

	private static long GetLastValue_Injected(ref ProfilerRecorder handle) { }

	[NativeMethod(IsThreadSafe = True)]
	private static double GetLastValueAsDouble(ProfilerRecorder handle) { }

	private static double GetLastValueAsDouble_Injected(ref ProfilerRecorder handle) { }

	[NativeMethod(IsThreadSafe = True)]
	private static bool GetRunning(ProfilerRecorder handle) { }

	private static bool GetRunning_Injected(ref ProfilerRecorder handle) { }

	public ProfilerRecorderSample GetSample(int index) { }

	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	private static ProfilerRecorderSample GetSampleInternal(ProfilerRecorder handle, int index) { }

	private static void GetSampleInternal_Injected(ref ProfilerRecorder handle, int index, out ProfilerRecorderSample ret) { }

	[NativeMethod(IsThreadSafe = True)]
	private static bool GetValid(ProfilerRecorder handle) { }

	private static bool GetValid_Injected(ref ProfilerRecorder handle) { }

	[NativeMethod(IsThreadSafe = True)]
	private static ProfilerMarkerDataUnit GetValueUnitType(ProfilerRecorder handle) { }

	private static ProfilerMarkerDataUnit GetValueUnitType_Injected(ref ProfilerRecorder handle) { }

	public void Start() { }

	public static ProfilerRecorder StartNew(ProfilerCategory category, string statName, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	public void Stop() { }

}

