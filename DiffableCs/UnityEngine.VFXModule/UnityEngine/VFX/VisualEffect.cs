namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/VisualEffect.h")]
[NativeHeader("Modules/VFX/Public/ScriptBindings/VisualEffectBindings.h")]
[RequireComponent(typeof(Transform))]
public class VisualEffect : Behaviour
{
	private VFXEventAttribute m_cachedEventAttribute; //Field offset: 0x18
	public Action<VFXOutputEventArgs> outputEventReceived; //Field offset: 0x20

	public int aliveParticleCount
	{
		 get { } //Length: 78
	}

	public bool culled
	{
		 get { } //Length: 78
	}

	public int initialEventID
	{
		[FreeFunction(Name = "VisualEffectBindings::GetInitialEventID", HasExplicitThis = True)]
		 get { } //Length: 78
		[FreeFunction(Name = "VisualEffectBindings::SetInitialEventID", HasExplicitThis = True)]
		 set { } //Length: 91
	}

	public string initialEventName
	{
		[FreeFunction(Name = "VisualEffectBindings::GetInitialEventName", HasExplicitThis = True)]
		 get { } //Length: 78
		[FreeFunction(Name = "VisualEffectBindings::SetInitialEventName", HasExplicitThis = True)]
		 set { } //Length: 93
	}

	public bool pause
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public float playRate
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public bool resetSeedOnPlay
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public uint startSeed
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	internal float time
	{
		internal get { } //Length: 78
	}

	public VisualEffectAsset visualEffectAsset
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public VisualEffect() { }

	public void AdvanceOneFrame() { }

	private void CheckValidVFXEventAttribute(VFXEventAttribute eventAttribute) { }

	public VFXEventAttribute CreateVFXEventAttribute() { }

	public int get_aliveParticleCount() { }

	public bool get_culled() { }

	[FreeFunction(Name = "VisualEffectBindings::GetInitialEventID", HasExplicitThis = True)]
	public int get_initialEventID() { }

	[FreeFunction(Name = "VisualEffectBindings::GetInitialEventName", HasExplicitThis = True)]
	public string get_initialEventName() { }

	public bool get_pause() { }

	public float get_playRate() { }

	public bool get_resetSeedOnPlay() { }

	public uint get_startSeed() { }

	internal float get_time() { }

	public VisualEffectAsset get_visualEffectAsset() { }

	public AnimationCurve GetAnimationCurve(int nameID) { }

	public AnimationCurve GetAnimationCurve(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<bool>", HasExplicitThis = True)]
	public bool GetBool(int nameID) { }

	public bool GetBool(string name) { }

	internal Bounds GetComputedBounds(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetComputedBounds", HasExplicitThis = True)]
	internal Bounds GetComputedBounds(int nameID) { }

	private void GetComputedBounds_Injected(int nameID, out Bounds ret) { }

	[FreeFunction(Name = "VisualEffectBindings::GetCurrentBoundsPadding", HasExplicitThis = True)]
	internal Vector3 GetCurrentBoundsPadding(int nameID) { }

	internal Vector3 GetCurrentBoundsPadding(string name) { }

	private void GetCurrentBoundsPadding_Injected(int nameID, out Vector3 ret) { }

	public float GetFloat(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<float>", HasExplicitThis = True)]
	public float GetFloat(int nameID) { }

	public Gradient GetGradient(int nameID) { }

	public Gradient GetGradient(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<GraphicsBuffer*>", HasExplicitThis = True)]
	internal GraphicsBuffer GetGraphicsBuffer(int nameID) { }

	internal GraphicsBuffer GetGraphicsBuffer(string name) { }

	public int GetInt(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<int>", HasExplicitThis = True)]
	public int GetInt(int nameID) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Matrix4x4f>", HasExplicitThis = True)]
	public Matrix4x4 GetMatrix4x4(int nameID) { }

	public Matrix4x4 GetMatrix4x4(string name) { }

	private void GetMatrix4x4_Injected(int nameID, out Matrix4x4 ret) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Mesh*>", HasExplicitThis = True)]
	public Mesh GetMesh(int nameID) { }

	public Mesh GetMesh(string name) { }

	public void GetOutputEventNames(List<String> names) { }

	public VFXParticleSystemInfo GetParticleSystemInfo(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetParticleSystemInfo", HasExplicitThis = True, ThrowsException = True)]
	public VFXParticleSystemInfo GetParticleSystemInfo(int nameID) { }

	private void GetParticleSystemInfo_Injected(int nameID, out VFXParticleSystemInfo ret) { }

	public void GetParticleSystemNames(List<String> names) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<SkinnedMeshRenderer*>", HasExplicitThis = True)]
	public SkinnedMeshRenderer GetSkinnedMeshRenderer(int nameID) { }

	public SkinnedMeshRenderer GetSkinnedMeshRenderer(string name) { }

	public void GetSpawnSystemInfo(int nameID, VFXSpawnerState spawnState) { }

	[FreeFunction(Name = "VisualEffectBindings::GetSpawnSystemInfo", HasExplicitThis = True, ThrowsException = True)]
	private void GetSpawnSystemInfo(int nameID, IntPtr spawnerState) { }

	public VFXSpawnerState GetSpawnSystemInfo(string name) { }

	public VFXSpawnerState GetSpawnSystemInfo(int nameID) { }

	public void GetSpawnSystemNames(List<String> names) { }

	public void GetSystemNames(List<String> names) { }

	public Texture GetTexture(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Texture*>", HasExplicitThis = True)]
	public Texture GetTexture(int nameID) { }

	[FreeFunction(Name = "VisualEffectBindings::GetTextureDimensionFromScript", HasExplicitThis = True)]
	public TextureDimension GetTextureDimension(int nameID) { }

	public TextureDimension GetTextureDimension(string name) { }

	public uint GetUInt(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<UInt32>", HasExplicitThis = True)]
	public uint GetUInt(int nameID) { }

	public Vector2 GetVector2(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Vector2f>", HasExplicitThis = True)]
	public Vector2 GetVector2(int nameID) { }

	private void GetVector2_Injected(int nameID, out Vector2 ret) { }

	public Vector3 GetVector3(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Vector3f>", HasExplicitThis = True)]
	public Vector3 GetVector3(int nameID) { }

	private void GetVector3_Injected(int nameID, out Vector3 ret) { }

	public Vector4 GetVector4(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::GetValueFromScript<Vector4f>", HasExplicitThis = True)]
	public Vector4 GetVector4(int nameID) { }

	private void GetVector4_Injected(int nameID, out Vector4 ret) { }

	public bool HasAnimationCurve(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<AnimationCurve*>", HasExplicitThis = True)]
	public bool HasAnimationCurve(int nameID) { }

	public bool HasAnySystemAwake() { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<bool>", HasExplicitThis = True)]
	public bool HasBool(int nameID) { }

	public bool HasBool(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<float>", HasExplicitThis = True)]
	public bool HasFloat(int nameID) { }

	public bool HasFloat(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Gradient*>", HasExplicitThis = True)]
	public bool HasGradient(int nameID) { }

	public bool HasGradient(string name) { }

	public bool HasGraphicsBuffer(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<GraphicsBuffer*>", HasExplicitThis = True)]
	public bool HasGraphicsBuffer(int nameID) { }

	public bool HasInt(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<int>", HasExplicitThis = True)]
	public bool HasInt(int nameID) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Matrix4x4f>", HasExplicitThis = True)]
	public bool HasMatrix4x4(int nameID) { }

	public bool HasMatrix4x4(string name) { }

	public bool HasMesh(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Mesh*>", HasExplicitThis = True)]
	public bool HasMesh(int nameID) { }

	public bool HasSkinnedMeshRenderer(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<SkinnedMeshRenderer*>", HasExplicitThis = True)]
	public bool HasSkinnedMeshRenderer(int nameID) { }

	public bool HasSystem(string name) { }

	public bool HasSystem(int nameID) { }

	public bool HasTexture(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Texture*>", HasExplicitThis = True)]
	public bool HasTexture(int nameID) { }

	public bool HasUInt(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<UInt32>", HasExplicitThis = True)]
	public bool HasUInt(int nameID) { }

	public bool HasVector2(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Vector2f>", HasExplicitThis = True)]
	public bool HasVector2(int nameID) { }

	public bool HasVector3(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Vector3f>", HasExplicitThis = True)]
	public bool HasVector3(int nameID) { }

	public bool HasVector4(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::HasValueFromScript<Vector4f>", HasExplicitThis = True)]
	public bool HasVector4(int nameID) { }

	[FreeFunction(Name = "VisualEffectBindings::Internal_GetAnimationCurveFromScript", HasExplicitThis = True)]
	private void Internal_GetAnimationCurve(int nameID, AnimationCurve curve) { }

	[FreeFunction(Name = "VisualEffectBindings::Internal_GetGradientFromScript", HasExplicitThis = True)]
	private void Internal_GetGradient(int nameID, Gradient gradient) { }

	[RequiredByNativeCode]
	private static VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(VisualEffect source) { }

	[RequiredByNativeCode]
	private static void InvokeOutputEventReceived_Internal(VisualEffect source, int eventNameId) { }

	public void Play() { }

	public void Play(VFXEventAttribute eventAttribute) { }

	internal void RecreateData() { }

	public void Reinit() { }

	internal void Reinit(bool sendInitialEventAndPrewarm = true) { }

	public void ResetOverride(string name) { }

	[FreeFunction(Name = "VisualEffectBindings::ResetOverrideFromScript", HasExplicitThis = True)]
	public void ResetOverride(int nameID) { }

	public void SendEvent(string eventName) { }

	public void SendEvent(string eventName, VFXEventAttribute eventAttribute) { }

	public void SendEvent(int eventNameID, VFXEventAttribute eventAttribute) { }

	public void SendEvent(int eventNameID) { }

	[FreeFunction(Name = "VisualEffectBindings::SendEventFromScript", HasExplicitThis = True)]
	private void SendEventFromScript(int eventNameID, VFXEventAttribute eventAttribute) { }

	[FreeFunction(Name = "VisualEffectBindings::SetInitialEventID", HasExplicitThis = True)]
	public void set_initialEventID(int value) { }

	[FreeFunction(Name = "VisualEffectBindings::SetInitialEventName", HasExplicitThis = True)]
	public void set_initialEventName(string value) { }

	public void set_pause(bool value) { }

	public void set_playRate(float value) { }

	public void set_resetSeedOnPlay(bool value) { }

	public void set_startSeed(uint value) { }

	public void set_visualEffectAsset(VisualEffectAsset value) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<AnimationCurve*>", HasExplicitThis = True)]
	public void SetAnimationCurve(int nameID, AnimationCurve c) { }

	public void SetAnimationCurve(string name, AnimationCurve c) { }

	public void SetBool(string name, bool b) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<bool>", HasExplicitThis = True)]
	public void SetBool(int nameID, bool b) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<float>", HasExplicitThis = True)]
	public void SetFloat(int nameID, float f) { }

	public void SetFloat(string name, float f) { }

	public void SetGradient(string name, Gradient g) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Gradient*>", HasExplicitThis = True)]
	public void SetGradient(int nameID, Gradient g) { }

	public void SetGraphicsBuffer(string name, GraphicsBuffer g) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<GraphicsBuffer*>", HasExplicitThis = True)]
	public void SetGraphicsBuffer(int nameID, GraphicsBuffer g) { }

	public void SetInt(string name, int i) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<int>", HasExplicitThis = True)]
	public void SetInt(int nameID, int i) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Matrix4x4f>", HasExplicitThis = True)]
	public void SetMatrix4x4(int nameID, Matrix4x4 v) { }

	public void SetMatrix4x4(string name, Matrix4x4 v) { }

	private void SetMatrix4x4_Injected(int nameID, ref Matrix4x4 v) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Mesh*>", HasExplicitThis = True)]
	public void SetMesh(int nameID, Mesh m) { }

	public void SetMesh(string name, Mesh m) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<SkinnedMeshRenderer*>", HasExplicitThis = True)]
	public void SetSkinnedMeshRenderer(int nameID, SkinnedMeshRenderer m) { }

	public void SetSkinnedMeshRenderer(string name, SkinnedMeshRenderer m) { }

	public void SetTexture(string name, Texture t) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Texture*>", HasExplicitThis = True)]
	public void SetTexture(int nameID, Texture t) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<UInt32>", HasExplicitThis = True)]
	public void SetUInt(int nameID, uint i) { }

	public void SetUInt(string name, uint i) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Vector2f>", HasExplicitThis = True)]
	public void SetVector2(int nameID, Vector2 v) { }

	public void SetVector2(string name, Vector2 v) { }

	private void SetVector2_Injected(int nameID, ref Vector2 v) { }

	public void SetVector3(string name, Vector3 v) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Vector3f>", HasExplicitThis = True)]
	public void SetVector3(int nameID, Vector3 v) { }

	private void SetVector3_Injected(int nameID, ref Vector3 v) { }

	[FreeFunction(Name = "VisualEffectBindings::SetValueFromScript<Vector4f>", HasExplicitThis = True)]
	public void SetVector4(int nameID, Vector4 v) { }

	public void SetVector4(string name, Vector4 v) { }

	private void SetVector4_Injected(int nameID, ref Vector4 v) { }

	public void Simulate(float stepDeltaTime, uint stepCount = 1) { }

	public void Stop() { }

	public void Stop(VFXEventAttribute eventAttribute) { }

}

