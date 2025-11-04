namespace UnityEngine.Playables;

[NativeHeader("Modules/Director/PlayableDirector.h")]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[RequiredByNativeCode]
public class PlayableDirector : Behaviour, IExposedPropertyTable
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> played; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> paused; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<PlayableDirector> stopped; //Field offset: 0x28

	public event Action<PlayableDirector> paused
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event Action<PlayableDirector> played
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event Action<PlayableDirector> stopped
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public double duration
	{
		 get { } //Length: 78
	}

	public DirectorWrapMode extrapolationMode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public double initialTime
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public PlayableAsset playableAsset
	{
		 get { } //Length: 191
		 set { } //Length: 93
	}

	public PlayableGraph playableGraph
	{
		 get { } //Length: 117
	}

	public bool playOnAwake
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public PlayState state
	{
		 get { } //Length: 78
	}

	public double time
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public DirectorUpdateMode timeUpdateMode
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public PlayableDirector() { }

	[CompilerGenerated]
	public void add_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void add_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void add_stopped(Action<PlayableDirector> value) { }

	[NativeMethod("ClearBindingFor")]
	public void ClearGenericBinding(object key) { }

	public override void ClearReferenceValue(PropertyName id) { }

	private override void ClearReferenceValue_Injected(ref PropertyName id) { }

	public void DeferredEvaluate() { }

	[NativeThrows]
	public void Evaluate() { }

	[NativeThrows]
	private void EvaluateNextFrame() { }

	public double get_duration() { }

	public DirectorWrapMode get_extrapolationMode() { }

	public double get_initialTime() { }

	public PlayableAsset get_playableAsset() { }

	public PlayableGraph get_playableGraph() { }

	public bool get_playOnAwake() { }

	public PlayState get_state() { }

	public double get_time() { }

	public DirectorUpdateMode get_timeUpdateMode() { }

	[NativeMethod("GetBindingFor")]
	public object GetGenericBinding(object key) { }

	private PlayableGraph GetGraphHandle() { }

	private void GetGraphHandle_Injected(out PlayableGraph ret) { }

	private bool GetPlayOnAwake() { }

	private PlayState GetPlayState() { }

	public override object GetReferenceValue(PropertyName id, out bool idValid) { }

	private override object GetReferenceValue_Injected(ref PropertyName id, out bool idValid) { }

	private DirectorWrapMode GetWrapMode() { }

	[NativeMethod("HasBinding")]
	internal bool HasGenericBinding(object key) { }

	private ScriptableObject Internal_GetPlayableAsset() { }

	[NativeThrows]
	private void Internal_SetGenericBinding(object key, object value) { }

	public void Pause() { }

	internal void Play(FrameRate frameRate) { }

	public void Play(PlayableAsset asset, DirectorWrapMode mode) { }

	[NativeThrows]
	public void Play() { }

	public void Play(PlayableAsset asset) { }

	[NativeThrows]
	private void PlayOnFrame(FrameRate frameRate) { }

	private void PlayOnFrame_Injected(ref FrameRate frameRate) { }

	internal void ProcessPendingGraphChanges() { }

	[NativeThrows]
	public void RebindPlayableGraphOutputs() { }

	[NativeThrows]
	public void RebuildGraph() { }

	[CompilerGenerated]
	public void remove_paused(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void remove_played(Action<PlayableDirector> value) { }

	[CompilerGenerated]
	public void remove_stopped(Action<PlayableDirector> value) { }

	[NativeHeader("Runtime/Director/Core/DirectorManager.h")]
	[StaticAccessor("GetDirectorManager()", StaticAccessorType::Dot (0))]
	internal static void ResetFrameTiming() { }

	public void Resume() { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorPause() { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorPlay() { }

	[RequiredByNativeCode]
	private void SendOnPlayableDirectorStop() { }

	public void set_extrapolationMode(DirectorWrapMode value) { }

	public void set_initialTime(double value) { }

	public void set_playableAsset(PlayableAsset value) { }

	public void set_playOnAwake(bool value) { }

	public void set_time(double value) { }

	public void set_timeUpdateMode(DirectorUpdateMode value) { }

	public void SetGenericBinding(object key, object value) { }

	private void SetPlayableAsset(ScriptableObject asset) { }

	private void SetPlayOnAwake(bool on) { }

	public override void SetReferenceValue(PropertyName id, object value) { }

	private override void SetReferenceValue_Injected(ref PropertyName id, object value) { }

	private void SetWrapMode(DirectorWrapMode mode) { }

	public void Stop() { }

}

