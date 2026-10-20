namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXSpawnerState.h")]
[RequiredByNativeCode]
public sealed class VFXSpawnerState : IDisposable
{
	private IntPtr m_Ptr; //Field offset: 0x10
	private bool m_Owner; //Field offset: 0x18
	private VFXEventAttribute m_WrapEventAttribute; //Field offset: 0x20

	public float deltaTime
	{
		 get { } //Length: 78
	}

	public VFXSpawnerLoopState loopState
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public bool playing
	{
		 get { } //Length: 84
		 set { } //Length: 105
	}

	public float spawnCount
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public float totalTime
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public VFXEventAttribute vfxEventAttribute
	{
		 get { } //Length: 99
	}

	public VFXSpawnerState() { }

	internal VFXSpawnerState(IntPtr ptr, bool owner) { }

	[RequiredByNativeCode]
	internal static VFXSpawnerState CreateSpawnerStateWrapper() { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public float get_deltaTime() { }

	public VFXSpawnerLoopState get_loopState() { }

	public bool get_playing() { }

	public float get_spawnCount() { }

	public float get_totalTime() { }

	public VFXEventAttribute get_vfxEventAttribute() { }

	internal IntPtr GetPtr() { }

	internal static IntPtr Internal_Create() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void Internal_Destroy(IntPtr ptr) { }

	internal VFXEventAttribute Internal_GetVFXEventAttribute() { }

	private void PrepareWrapper() { }

	private void Release() { }

	public void set_loopState(VFXSpawnerLoopState value) { }

	public void set_playing(bool value) { }

	public void set_spawnCount(float value) { }

	public void set_totalTime(float value) { }

	[RequiredByNativeCode]
	internal void SetWrapValue(IntPtr ptrToSpawnerState, IntPtr ptrToEventAttribute) { }

}

