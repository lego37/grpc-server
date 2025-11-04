namespace Uncapped.Instrumentation;

public class ProfilerTimings
{
	internal enum KnownStatGroups
	{
		DynamicResolution = 0,
	}

	private class PerformanceData : IEquatable<PerformanceData>
	{
		private const int DefaultDataCapacity = 150; //Field offset: 0x0
		private int _refCount; //Field offset: 0x10
		private PerformanceDataKey _key; //Field offset: 0x18
		private float _currentValue; //Field offset: 0x30
		private RingBuffer<Single> _data; //Field offset: 0x38
		private Vector2 _globalMinMaxValue; //Field offset: 0x40
		private Vector2 _nextMinMaxValue; //Field offset: 0x48
		private Nullable<Vector2> _minMaxFilter; //Field offset: 0x50
		private int _globalFrameCount; //Field offset: 0x5C
		private float _globalAccumulatedValue; //Field offset: 0x60
		private float _prevAccumulatedValue; //Field offset: 0x64
		private ProfilerRecorder _metricRecorder; //Field offset: 0x68
		private bool _useRecorderCurrentOverLastValue; //Field offset: 0x70
		private bool _isInDetailedTracking; //Field offset: 0x71
		private int _localFrameCount; //Field offset: 0x74
		private float _localAccumulatedValue; //Field offset: 0x78
		private PriorityQueue<Single, Single> _slowestFrames; //Field offset: 0x80

		public bool IsInDetailedTracking
		{
			 get { } //Length: 5
		}

		public float LatestValue
		{
			 get { } //Length: 6
		}

		public PerformanceData(PerformanceDataKey key, bool useCurrentOverLastValue, Nullable<Vector2> minMaxFilter = null) { }

		public PerformanceData(PerformanceDataSetting setting) { }

		public void AddRef() { }

		public override bool Equals(PerformanceData other) { }

		public virtual bool Equals(object obj) { }

		public bool get_IsInDetailedTracking() { }

		public float get_LatestValue() { }

		public IReadOnlyCollection<Single> GetData() { }

		public virtual int GetHashCode() { }

		public PerformanceDataReport GetRunningReport() { }

		public bool RemoveRef() { }

		public void StartDetailedTracking() { }

		public PerformanceDataReport StopDetailedTrackingAndReport() { }

		public void UpdateMetric() { }

	}

	internal struct PerformanceDataKey : IEquatable<PerformanceDataKey>
	{
		private bool _cached; //Field offset: 0x0
		private int _cachedHashCode; //Field offset: 0x4
		private ProfilerCategory _category; //Field offset: 0x8
		private string _statName; //Field offset: 0x10

		public ProfilerCategory Category
		{
			[IsReadOnly]
			 get { } //Length: 5
			 set { } //Length: 8
		}

		public string StatName
		{
			[IsReadOnly]
			 get { } //Length: 5
			 set { } //Length: 82
		}

		public void Cache() { }

		public override bool Equals(PerformanceDataKey other) { }

		public virtual bool Equals(object obj) { }

		[IsReadOnly]
		public ProfilerCategory get_Category() { }

		[IsReadOnly]
		public string get_StatName() { }

		public virtual int GetHashCode() { }

		[IsReadOnly]
		private int GetHashCodeImpl() { }

		public static PerformanceDataKey GetKey(ProfilerCategory category, string statName) { }

		public void set_Category(ProfilerCategory value) { }

		public void set_StatName(string value) { }

		public virtual string ToString() { }

	}

	internal struct PerformanceDataReport
	{
		public int TotalFrameCount; //Field offset: 0x0
		public int TrackedFrameCount; //Field offset: 0x4
		public float LocalAverage; //Field offset: 0x8
		public float GlobalAverage; //Field offset: 0xC
		public Vector2 GlobalMinMax; //Field offset: 0x10
		public Single[] SlowestFrames; //Field offset: 0x18

	}

	internal struct PerformanceDataSetting
	{
		public PerformanceDataKey Key; //Field offset: 0x0
		public bool UseCurrentValueOverLastValue; //Field offset: 0x18
		public Nullable<Vector2> MinMaxFilter; //Field offset: 0x1C

		public PerformanceDataSetting(PerformanceDataKey key, bool useCurrentOverLastValue = false, Nullable<Vector2> minMaxFilter = null) { }

	}

	public static readonly KnownStatGroups[] RuntimeRequiredGroups; //Field offset: 0x0
	private const int ExpectedStatsAtOnce = 20; //Field offset: 0x0
	private static readonly Vector2 MinMaxAllowedGpuTiming_ms; //Field offset: 0x8
	private static readonly PerformanceDataSetting[] RequiredDynamicResolutionStats; //Field offset: 0x10
	private static readonly PerformanceDataSetting[][] RequiredKnownStatGroupKeys; //Field offset: 0x18
	private Dictionary<PerformanceDataKey, PerformanceData> _performanceData; //Field offset: 0x10
	private string _lastProfileModulesValue; //Field offset: 0x18

	private static ProfilerTimings() { }

	public ProfilerTimings() { }

	public void AddMarker(ProfilerCategory cat, string statName) { }

	public void ClearMarkers() { }

	public void EnumerateProfilerStats() { }

	public float GetLatestMarkerValue(PerformanceDataKey markerKey) { }

	public string GetLatestMarkerValuesCsv() { }

	public IEnumerable<String> GetMarkerStatNames() { }

	public PerformanceDataReport GetRunningReport(PerformanceDataKey markerKey) { }

	public void Init() { }

	public void ProcessUpdate() { }

	public static List<PerformanceDataKey> ReadMarkersFromCsv(string fileName) { }

	public void SetMarkers(List<PerformanceDataKey> keys) { }

	public void Shutdown() { }

	public void StartDetailedTracking(PerformanceDataKey key) { }

	public PerformanceDataReport StopDetailedTrackingAndReport(PerformanceDataKey key) { }

	public void TrackStat(PerformanceDataKey statKey) { }

	private void TrackStat(PerformanceDataSetting setting) { }

	public void UntrackStat(PerformanceDataKey statKey) { }

}

