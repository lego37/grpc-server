namespace Uncapped;

[TypeIcon(typeof(IList))]
[UnitCategory("RGame")]
public class GetUnit : Unit
{
	[CompilerGenerated]
	private sealed class <Get>d__10 : IEnumerable<UInt32>, IEnumerable, IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private uint <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private Flow flow; //Field offset: 0x20
		public Flow <>3__flow; //Field offset: 0x28
		public GetUnit <>4__this; //Field offset: 0x30
		private IGameInstance <rgame>5__2; //Field offset: 0x38
		private AIPlayerProcess <aiPlayer>5__3; //Field offset: 0x40
		private Enumerator <>7__wrap3; //Field offset: 0x48

		private override uint System.Collections.Generic.IEnumerator<System.UInt32>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 72
		}

		[DebuggerHidden]
		public <Get>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

		[DebuggerHidden]
		private override uint System.Collections.Generic.IEnumerator<System.UInt32>.get_Current() { }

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
	private bool <AllAlive>k__BackingField; //Field offset: 0x90
	[DoNotSerialize]
	public ValueInput UnitDef; //Field offset: 0x98
	[CompilerGenerated]
	private ValueOutput <Unit>k__BackingField; //Field offset: 0xA0

	[Inspectable]
	[Serialize]
	[UnitHeaderInspectable("AllAlive")]
	public bool AllAlive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ValueOutput Unit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public GetUnit() { }

	protected virtual void Definition() { }

	[IteratorStateMachine(typeof(<Get>d__10))]
	private IEnumerable<UInt32> Get(Flow flow) { }

	[CompilerGenerated]
	public bool get_AllAlive() { }

	[CompilerGenerated]
	public ValueOutput get_Unit() { }

	[CompilerGenerated]
	public void set_AllAlive(bool value) { }

	[CompilerGenerated]
	private void set_Unit(ValueOutput value) { }

}

