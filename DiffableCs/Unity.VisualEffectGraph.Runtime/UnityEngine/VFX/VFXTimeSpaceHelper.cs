namespace UnityEngine.VFX;

internal static class VFXTimeSpaceHelper
{
	[CompilerGenerated]
	private sealed class <CollectClipEvents>d__1 : IEnumerable<VisualEffectPlayableSerializedEvent>, IEnumerable, IEnumerator<VisualEffectPlayableSerializedEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private VisualEffectPlayableSerializedEvent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x48
		private VisualEffectControlClip source; //Field offset: 0x50
		public VisualEffectControlClip <>3__source; //Field offset: 0x58
		private Enumerator<ClipEvent> <>7__wrap1; //Field offset: 0x60
		private VisualEffectPlayableSerializedEvent <eventExit>5__3; //Field offset: 0xC0

		private override VisualEffectPlayableSerializedEvent System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 27
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <CollectClipEvents>d__1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<VisualEffectPlayableSerializedEvent> System.Collections.Generic.IEnumerable<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.GetEnumerator() { }

		[DebuggerHidden]
		private override VisualEffectPlayableSerializedEvent System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.get_Current() { }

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
	private sealed class <GetEventNormalizedSpace>d__3 : IEnumerable<VisualEffectPlayableSerializedEvent>, IEnumerable, IEnumerator<VisualEffectPlayableSerializedEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private VisualEffectPlayableSerializedEvent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x48
		private IEnumerable<VisualEffectPlayableSerializedEvent> events; //Field offset: 0x50
		public IEnumerable<VisualEffectPlayableSerializedEvent> <>3__events; //Field offset: 0x58
		private PlayableTimeSpace space; //Field offset: 0x60
		public PlayableTimeSpace <>3__space; //Field offset: 0x64
		private double clipStart; //Field offset: 0x68
		public double <>3__clipStart; //Field offset: 0x70
		private double clipEnd; //Field offset: 0x78
		public double <>3__clipEnd; //Field offset: 0x80
		private IEnumerator<VisualEffectPlayableSerializedEvent> <>7__wrap1; //Field offset: 0x88

		private override VisualEffectPlayableSerializedEvent System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 27
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetEventNormalizedSpace>d__3(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<VisualEffectPlayableSerializedEvent> System.Collections.Generic.IEnumerable<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.GetEnumerator() { }

		[DebuggerHidden]
		private override VisualEffectPlayableSerializedEvent System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectPlayableSerializedEvent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[IteratorStateMachine(typeof(<CollectClipEvents>d__1))]
	private static IEnumerable<VisualEffectPlayableSerializedEvent> CollectClipEvents(VisualEffectControlClip source) { }

	public static IEnumerable<VisualEffectPlayableSerializedEvent> GetEventNormalizedSpace(PlayableTimeSpace space, VisualEffectControlPlayableBehaviour source) { }

	public static IEnumerable<VisualEffectPlayableSerializedEvent> GetEventNormalizedSpace(PlayableTimeSpace space, VisualEffectControlClip source, bool clipEvents) { }

	[IteratorStateMachine(typeof(<GetEventNormalizedSpace>d__3))]
	private static IEnumerable<VisualEffectPlayableSerializedEvent> GetEventNormalizedSpace(PlayableTimeSpace space, IEnumerable<VisualEffectPlayableSerializedEvent> events, double clipStart, double clipEnd) { }

	public static double GetTimeInSpace(PlayableTimeSpace srcSpace, double srcTime, PlayableTimeSpace dstSpace, double clipStart, double clipEnd) { }

}

