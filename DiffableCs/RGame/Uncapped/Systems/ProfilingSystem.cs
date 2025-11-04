namespace Uncapped.Systems;

public class ProfilingSystem : IGameplaySystem, IUpdateGameSystem
{
	[CompilerGenerated]
	private sealed class <Headers>d__14 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ProfilingSystem <>4__this; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Double>>> <>7__wrap1; //Field offset: 0x30
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Int64>>> <>7__wrap2; //Field offset: 0x50

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Headers>d__14(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <MaxValue>d__16 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ProfilingSystem <>4__this; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Double>>> <>7__wrap1; //Field offset: 0x30
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Int64>>> <>7__wrap2; //Field offset: 0x50

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <MaxValue>d__16(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <Values>d__15 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ProfilingSystem <>4__this; //Field offset: 0x28
		private int index; //Field offset: 0x30
		public int <>3__index; //Field offset: 0x34
		private ValueTuple<Single, Int64> <timinginfo>5__2; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Double>>> <>7__wrap2; //Field offset: 0x48
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
		private Enumerator<ValueTuple<ProfilerRecorder, DataToCollect`1<Int64>>> <>7__wrap3; //Field offset: 0x68

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <Values>d__15(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class DataToCollect
	{
		public string StatName; //Field offset: 0x0
		public List<T> OverTime; //Field offset: 0x0
		public T Max; //Field offset: 0x0
		public Func<T, String> Output; //Field offset: 0x0

		public DataToCollect`1() { }

	}

	private static Char[] QuotedChars; //Field offset: 0x0
	private static readonly string ProfilingFileLocation; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
	private List<ValueTuple`2<ProfilerRecorder, DataToCollect`1<Double>>> _cpuTimeRecorders; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"recorder", "data"}])]
	private List<ValueTuple`2<ProfilerRecorder, DataToCollect`1<Int64>>> _snapShotRecorders; //Field offset: 0x18
	private List<ValueTuple`2<Single, Int64>> _timingRecord; //Field offset: 0x20
	private long _recordFrequencyMS; //Field offset: 0x28
	private Stopwatch _stopWatch; //Field offset: 0x30
	private Simulation _sim; //Field offset: 0x38

	private static ProfilingSystem() { }

	public ProfilingSystem(IGameDependenciesProvider deps) { }

	private void AddRecorder(ProfilerCategory category, string name, Func<T, String> output, int sampleCount, long reserve, ref List<ValueTuple`2<ProfilerRecorder, DataToCollect`1<T>>>& recorders) { }

	private static double GetRecorderFrameAverage(ProfilerRecorder recorder) { }

	[IteratorStateMachine(typeof(<Headers>d__14))]
	private IEnumerable<String> Headers() { }

	[IteratorStateMachine(typeof(<MaxValue>d__16))]
	private IEnumerable<String> MaxValue() { }

	private void Simulation_GameCompletedEvent(object sender, GameCompletedEventArgs e) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs e) { }

	private string ToLastValue(long value) { }

	private string ToMSValue(double value) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.IUpdateGameSystem.Update() { }

	[IteratorStateMachine(typeof(<Values>d__15))]
	private IEnumerable<String> Values(int index) { }

	private static void WriteHeader(IEnumerable<String> fi, TextWriter w) { }

	public static void WriteObjectToLine(IEnumerable<String> columns, TextWriter w) { }

}

