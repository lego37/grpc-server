namespace Uncapped.Collections.ComponentBuffers;

public class SimFrameComponentBufferUsageMetrics
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, BufferMetrics>, String> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__6_0(KeyValuePair<String, BufferMetrics> entry) { }

	}

	private class BufferMetrics : IEquatable<BufferMetrics>
	{
		[CompilerGenerated]
		private int <CapacityUsed>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <ReservedCapacity>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private int <MaxValueEncountered>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <ReservedMaxValue>k__BackingField; //Field offset: 0x1C

		public internal int CapacityUsed
		{
			[CompilerGenerated]
			 get { } //Length: 112
			[CompilerGenerated]
			internal set { } //Length: 876
		}

		public float CapacityUsedPercent
		{
			 get { } //Length: 36
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 175
		}

		public int MaxValueDelta
		{
			 get { } //Length: 7
		}

		public float MaxValueDeltaPercent
		{
			 get { } //Length: 36
		}

		public internal int MaxValueEncountered
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public internal int ReservedCapacity
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public internal int ReservedMaxValue
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			internal set { } //Length: 4
		}

		public int UnusedCapacity
		{
			 get { } //Length: 7
		}

		public BufferMetrics() { }

		[CompilerGenerated]
		protected BufferMetrics(BufferMetrics original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override BufferMetrics <Clone>$() { }

		public void Aggregate(in BufferMetrics other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BufferMetrics other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public int get_CapacityUsed() { }

		public float get_CapacityUsedPercent() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		public int get_MaxValueDelta() { }

		public float get_MaxValueDeltaPercent() { }

		[CompilerGenerated]
		public int get_MaxValueEncountered() { }

		[CompilerGenerated]
		public int get_ReservedCapacity() { }

		[CompilerGenerated]
		public int get_ReservedMaxValue() { }

		public int get_UnusedCapacity() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BufferMetrics left, BufferMetrics right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BufferMetrics left, BufferMetrics right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		internal void set_CapacityUsed(int value) { }

		[CompilerGenerated]
		internal void set_MaxValueEncountered(int value) { }

		[CompilerGenerated]
		internal void set_ReservedCapacity(int value) { }

		[CompilerGenerated]
		internal void set_ReservedMaxValue(int value) { }

		public virtual string ToString() { }

	}

	private Dictionary<String, BufferMetrics> _metricsMap; //Field offset: 0x10

	public SimFrameComponentBufferUsageMetrics() { }

	public void Aggregate(in SimFrameComponentBufferUsageMetrics other) { }

	public void Capture(IReadOnlySparseDataSet_Common<T> buffer, string bufferName) { }

	public void Capture(ComponentArrayBuffer<T> buffer, string bufferName) { }

	public void Capture(FixedCapacityArray<T> fixedArray, string bufferName) { }

	public virtual string ToString() { }

}

