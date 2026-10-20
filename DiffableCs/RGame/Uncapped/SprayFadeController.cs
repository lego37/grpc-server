namespace Uncapped;

public class SprayFadeController : MonoBehaviour, IInitializeHandler
{
	[CompilerGenerated]
	private sealed class <FadeCoroutine>d__16 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public SprayFadeController <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <FadeCoroutine>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly int NormalizedLifetime; //Field offset: 0x0
	[SerializeField]
	private DecalProjector _decalProjector; //Field offset: 0x20
	[SerializeField]
	private float _fadeDuration; //Field offset: 0x28
	[SerializeField]
	private float _totalDuration; //Field offset: 0x2C
	[SerializeField]
	private GameObject _spawnVfx; //Field offset: 0x30
	private CoroutineHandle _fadeCoroutine; //Field offset: 0x38
	private float _spawnInTime; //Field offset: 0x3C
	private float _fadeStartTime; //Field offset: 0x40
	private float _fadeEndTime; //Field offset: 0x44
	private PoolObject<GameObject> _poolObject; //Field offset: 0x48
	private Action _releaseAction; //Field offset: 0x58

	private static SprayFadeController() { }

	public SprayFadeController() { }

	private float CalculateNormalizedLifetime() { }

	private void CompleteRelease() { }

	[IteratorStateMachine(typeof(<FadeCoroutine>d__16))]
	private IEnumerator<Single> FadeCoroutine() { }

	public void RemoveImmediately() { }

	public void ScheduleFadeAndRelease(PoolObject<GameObject> poolObj, Action releaseAction) { }

	public void StartFade() { }

	public void TriggerSpawnInVisual() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

